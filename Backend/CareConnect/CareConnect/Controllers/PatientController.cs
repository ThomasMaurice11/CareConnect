using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CareConnect.Data;
using CareConnect.DTOs.Patient;
using CareConnect.DTOs.Shared;
using CareConnect.Models;

namespace CareConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Patient")]
public class PatientController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public PatientController(ApplicationDbContext context, IConfiguration configuration, IWebHostEnvironment environment)
    {
        _context = context;
        _configuration = configuration;
        _environment = environment;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("UserId")?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    // Profile Management
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (patient == null)
        {
            return NotFound("Patient profile not found.");
        }

        return Ok(new PatientProfileDto
        {
            Id = patient.Id,
            UserId = patient.UserId,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            DateOfBirth = patient.DateOfBirth,
            PhoneNumber = patient.PhoneNumber,
            Address = patient.Address,
            ProfileImageUrl = patient.ProfileImageUrl
        });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdatePatientProfileDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (patient == null)
        {
            return NotFound("Patient profile not found.");
        }

        if (!string.IsNullOrEmpty(dto.FirstName))
            patient.FirstName = dto.FirstName;
        if (!string.IsNullOrEmpty(dto.LastName))
            patient.LastName = dto.LastName;
        if (dto.DateOfBirth.HasValue)
            patient.DateOfBirth = dto.DateOfBirth;
        if (dto.PhoneNumber != null)
            patient.PhoneNumber = dto.PhoneNumber;
        if (dto.Address != null)
            patient.Address = dto.Address;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Profile updated successfully." });
    }

    [HttpDelete("profile")]
    public async Task<IActionResult> DeleteProfile()
    {
        var userId = GetCurrentUserId();
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
        {
            return NotFound("User not found.");
        }

        user.IsActive = false;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Profile deactivated successfully." });
    }

    [HttpPost("upload-profile-image")]
    public async Task<IActionResult> UploadProfileImage(IFormFile? file)
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (patient == null)
        {
            return NotFound("Patient profile not found.");
        }

        // If no file provided, return current image URL or null
        if (file == null || file.Length == 0)
        {
            return Ok(new { imageUrl = patient.ProfileImageUrl });
        }

        // Validate file
        var maxFileSize = _configuration.GetValue<long>("FileUpload:MaxFileSize", 5242880);
        var allowedExtensions = _configuration.GetSection("FileUpload:AllowedExtensions").Get<string[]>() ?? new[] { ".jpg", ".jpeg", ".png" };

        if (file.Length > maxFileSize)
        {
            return BadRequest("File size exceeds maximum allowed size (5MB).");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest($"File type not allowed. Allowed types: {string.Join(", ", allowedExtensions)}");
        }

        // Delete old image if exists
        if (!string.IsNullOrEmpty(patient.ProfileImageUrl))
        {
            var oldImagePath = Path.Combine(_environment.WebRootPath, patient.ProfileImageUrl.TrimStart('/'));
            if (System.IO.File.Exists(oldImagePath))
            {
                System.IO.File.Delete(oldImagePath);
            }
        }

        // Generate unique filename
        var fileName = $"profile_{userId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
        var imagesPath = Path.Combine(_environment.WebRootPath, "images", "profiles");
        Directory.CreateDirectory(imagesPath);
        var filePath = Path.Combine(imagesPath, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Update database
        patient.ProfileImageUrl = $"/images/profiles/{fileName}";
        await _context.SaveChangesAsync();

        return Ok(new { imageUrl = patient.ProfileImageUrl });
    }

    // Doctor Search
    [HttpGet("doctors/search")]
    [AllowAnonymous] // Allow search without authentication for public access
    public async Task<IActionResult> SearchDoctors([FromQuery] DoctorSearchRequestDto request)
    {
        var query = _context.Doctors
            .Include(d => d.User)
            .Include(d => d.Clinics)
            .ThenInclude(c => c.Slots)
            .Where(d => d.User.IsActive && d.IsVerified);

        // Filter by specialty
        if (!string.IsNullOrEmpty(request.Specialty))
        {
            query = query.Where(d => d.Specialty.Contains(request.Specialty));
        }

        // Filter by location
        if (!string.IsNullOrEmpty(request.Location))
        {
            query = query.Where(d => d.Clinics.Any(c => 
                c.City.Contains(request.Location) || 
                c.Country.Contains(request.Location)));
        }

        // Filter by rating
        if (request.MinRating.HasValue)
        {
            query = query.Where(d => d.Rating >= request.MinRating.Value);
        }

        // Removed the slots filter - allow doctors without clinics/slots to appear
        // This allows newly registered doctors to appear even if they haven't set up clinics yet

        var totalCount = await query.CountAsync();

        var doctors = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new DoctorSearchResponseDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Specialty = d.Specialty,
                Bio = d.Bio,
                Rating = d.Rating,
                ProfileImageUrl = d.ProfileImageUrl,
                IsVerified = d.IsVerified,
                ClinicLocations = d.Clinics.Select(c => $"{c.City}, {c.Country}").Distinct().ToList(),
                Clinics = d.Clinics.Select(c => new DTOs.Doctor.ClinicDto
                {
                    Id = c.Id,
                    DoctorId = c.DoctorId,
                    Name = c.Name,
                    Address = c.Address,
                    City = c.City,
                    Country = c.Country,
                    PhoneNumber = c.PhoneNumber,
                    Email = c.Email,
                    LocationEmbedCode = c.LocationEmbedCode,
                    IsVerified = c.IsVerified,
                    OperatingHours = c.OperatingHours.Select(oh => new DTOs.Doctor.OperatingHoursDto
                    {
                        Id = oh.Id,
                        DayOfWeek = oh.DayOfWeek,
                        StartTime = oh.StartTime,
                        EndTime = oh.EndTime,
                        IsClosed = oh.IsClosed
                    }).ToList()
                }).ToList()
            })
            .ToListAsync();

        return Ok(new
        {
            doctors,
            totalCount,
            page = request.Page,
            pageSize = request.PageSize
        });
    }

    // Appointment Management
    [HttpPost("appointments")]
    public async Task<IActionResult> BookAppointment([FromBody] CreateAppointmentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        // Validate clinic
        var clinic = await _context.Clinics
            .Include(c => c.Doctor)
            .ThenInclude(d => d.User)
            .FirstOrDefaultAsync(c => c.Id == dto.ClinicId);
        
        if (clinic == null)
        {
            return BadRequest("Invalid clinic.");
        }

        var doctor = clinic.Doctor;
        if (doctor == null || !doctor.User.IsActive || !doctor.IsVerified)
        {
            return BadRequest("Invalid or unverified doctor.");
        }

        // Validate slot
        var slot = await _context.Slots
            .FirstOrDefaultAsync(s => s.SlotId == dto.SlotId && s.ClinicId == dto.ClinicId);
        
        if (slot == null)
        {
            return BadRequest("Invalid slot for this clinic.");
        }

        if (slot.Disabled)
        {
            return BadRequest("This slot is disabled.");
        }

        // Check if slot is already booked on this date
        var existingAppointment = await _context.Appointments
            .AnyAsync(a => a.SlotId == dto.SlotId &&
                          a.AppointmentDate.Date == dto.AppointmentDate.Date &&
                          a.Status != AppointmentStatus.Cancelled);
        
        if (existingAppointment)
        {
            return BadRequest("This slot is already booked for this date.");
        }

        // Check for patient's time conflicts on the same date
        var patientConflict = await _context.Appointments
            .AnyAsync(a => a.UserId == userId &&
                          a.AppointmentDate.Date == dto.AppointmentDate.Date &&
                          a.Status != AppointmentStatus.Cancelled);
        
        if (patientConflict)
        {
            return BadRequest("You already have an appointment on this date.");
        }

        // Create appointment
        var appointment = new Appointment
        {
            UserId = userId,
            ClinicId = dto.ClinicId,
            SlotId = dto.SlotId,
            AppointmentDate = dto.AppointmentDate,
            PatientNotes = dto.PatientNotes,
            PetName = dto.PetName,
            Breed = dto.Breed,
            PetType = dto.PetType,
            ReasonForVisit = dto.ReasonForVisit,
            Status = AppointmentStatus.Confirmed,
            CreatedAt = DateTime.UtcNow
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        // Create notification
        await CreateNotificationAsync(doctor.UserId, "Appointment Booked", 
            $"New appointment booked with {patient.FirstName} {patient.LastName} on {dto.AppointmentDate:yyyy-MM-dd} at {slot.StartTime:hh\\:mm}", 
            NotificationType.AppointmentBooked);

        return Ok(new AppointmentDto
        {
            AppointmentId = appointment.AppointmentId,
            PatientId = patient.Id,
            PatientName = $"{patient.FirstName} {patient.LastName}",
            DoctorId = doctor.Id,
            DoctorName = $"Dr. {doctor.FirstName} {doctor.LastName}",
            ClinicId = appointment.ClinicId,
            ClinicName = clinic.Name,
            SlotId = appointment.SlotId,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            AppointmentDate = appointment.AppointmentDate,
            Status = appointment.Status.ToString(),
            PatientNotes = appointment.PatientNotes,
            DoctorNotes = appointment.DoctorNotes,
            PetName = appointment.PetName,
            Breed = appointment.Breed,
            PetType = appointment.PetType,
            ReasonForVisit = appointment.ReasonForVisit,
            CreatedAt = appointment.CreatedAt
        });
    }

    [HttpGet("appointments")]
    public async Task<IActionResult> GetMyAppointments()
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var appointments = await _context.Appointments
            .Include(a => a.Clinic)
            .ThenInclude(c => c.Doctor)
            .Include(a => a.Slot)
            .Include(a => a.User)
            .ThenInclude(u => u.Patient)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.AppointmentDate)
            .ThenBy(a => a.Slot.StartTime)
            .Select(a => new AppointmentDto
            {
                AppointmentId = a.AppointmentId,
                PatientId = a.User.Patient != null ? a.User.Patient.Id : 0,
                PatientName = a.User.Patient != null ? $"{a.User.Patient.FirstName} {a.User.Patient.LastName}" : a.User.Username,
                DoctorId = a.Clinic.Doctor.Id,
                DoctorName = $"Dr. {a.Clinic.Doctor.FirstName} {a.Clinic.Doctor.LastName}",
                ClinicId = a.ClinicId,
                ClinicName = a.Clinic.Name,
                SlotId = a.SlotId,
                StartTime = a.Slot.StartTime,
                EndTime = a.Slot.EndTime,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status.ToString(),
                PatientNotes = a.PatientNotes,
                DoctorNotes = a.DoctorNotes,
                PetName = a.PetName,
                Breed = a.Breed,
                PetType = a.PetType,
                ReasonForVisit = a.ReasonForVisit,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        return Ok(appointments);
    }

    [HttpGet("doctors/{doctorId}/slots")]
    public async Task<IActionResult> GetAvailableSlots(int doctorId, [FromQuery] int clinicId, [FromQuery] DateTime? date)
    {
        // Get clinic to verify it belongs to the doctor
        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == clinicId && c.DoctorId == doctorId);
        
        if (clinic == null)
        {
            return NotFound("Clinic not found for this doctor.");
        }

        // Get all non-disabled slots for this clinic
        var slots = await _context.Slots
            .Where(s => s.ClinicId == clinicId && !s.Disabled)
            .OrderBy(s => s.StartTime)
            .Select(s => new SlotDto
            {
                SlotId = s.SlotId,
                ClinicId = s.ClinicId,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Disabled = s.Disabled,
                DisabledDate = s.DisabledDate
            })
            .ToListAsync();

        // If date is provided, filter out slots that are already booked on that date
        if (date.HasValue)
        {
            var bookedSlotIds = await _context.Appointments
                .Where(a => a.ClinicId == clinicId && 
                           a.AppointmentDate.Date == date.Value.Date &&
                           a.Status != AppointmentStatus.Cancelled)
                .Select(a => a.SlotId)
                .ToListAsync();

            slots = slots.Where(s => !bookedSlotIds.Contains(s.SlotId)).ToList();
        }

        return Ok(slots);
    }

    [HttpGet("appointments/{id}")]
    public async Task<IActionResult> GetAppointment(int id)
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var appointment = await _context.Appointments
            .Include(a => a.Clinic)
            .ThenInclude(c => c.Doctor)
            .Include(a => a.Slot)
            .Include(a => a.User)
            .ThenInclude(u => u.Patient)
            .Where(a => a.AppointmentId == id && a.UserId == userId)
            .Select(a => new AppointmentDto
            {
                AppointmentId = a.AppointmentId,
                PatientId = a.User.Patient != null ? a.User.Patient.Id : 0,
                PatientName = a.User.Patient != null ? $"{a.User.Patient.FirstName} {a.User.Patient.LastName}" : a.User.Username,
                DoctorId = a.Clinic.Doctor.Id,
                DoctorName = $"Dr. {a.Clinic.Doctor.FirstName} {a.Clinic.Doctor.LastName}",
                ClinicId = a.ClinicId,
                ClinicName = a.Clinic.Name,
                SlotId = a.SlotId,
                StartTime = a.Slot.StartTime,
                EndTime = a.Slot.EndTime,
                AppointmentDate = a.AppointmentDate,
                Status = a.Status.ToString(),
                PatientNotes = a.PatientNotes,
                DoctorNotes = a.DoctorNotes,
                PetName = a.PetName,
                Breed = a.Breed,
                PetType = a.PetType,
                ReasonForVisit = a.ReasonForVisit,
                CreatedAt = a.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (appointment == null)
        {
            return NotFound("Appointment not found.");
        }

        return Ok(appointment);
    }

    [HttpPut("appointments/{id}")]
    public async Task<IActionResult> UpdateAppointment(int id, [FromBody] UpdateAppointmentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == id && a.UserId == userId);

        if (appointment == null)
        {
            return NotFound("Appointment not found.");
        }

        if (appointment.Status == AppointmentStatus.Completed)
        {
            return BadRequest("Cannot update completed appointment.");
        }

        if (dto.AppointmentDate.HasValue)
            appointment.AppointmentDate = dto.AppointmentDate.Value;
        if (dto.SlotId.HasValue)
        {
            // Validate new slot belongs to same clinic
            var newSlot = await _context.Slots
                .FirstOrDefaultAsync(s => s.SlotId == dto.SlotId.Value && s.ClinicId == appointment.ClinicId && !s.Disabled);
            if (newSlot == null)
            {
                return BadRequest("Invalid slot for this clinic.");
            }
            // Check if slot is already booked on the appointment date
            var slotBooked = await _context.Appointments
                .AnyAsync(a => a.SlotId == dto.SlotId.Value && 
                             a.AppointmentDate.Date == (dto.AppointmentDate ?? appointment.AppointmentDate).Date &&
                             a.AppointmentId != id &&
                             a.Status != AppointmentStatus.Cancelled);
            if (slotBooked)
            {
                return BadRequest("This slot is already booked for this date.");
            }
            appointment.SlotId = dto.SlotId.Value;
        }
        if (dto.PatientNotes != null)
            appointment.PatientNotes = dto.PatientNotes;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Appointment updated successfully." });
    }

    [HttpDelete("appointments/{id}")]
    public async Task<IActionResult> CancelAppointment(int id)
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var appointment = await _context.Appointments
            .Include(a => a.Clinic)
            .ThenInclude(c => c.Doctor)
            .FirstOrDefaultAsync(a => a.AppointmentId == id && a.UserId == userId);

        if (appointment == null)
        {
            return NotFound("Appointment not found.");
        }

        if (appointment.Status == AppointmentStatus.Completed)
        {
            return BadRequest("Cannot cancel completed appointment.");
        }

        appointment.Status = AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync();

        // Create notification
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == appointment.Clinic.DoctorId);
        if (doctor != null)
        {
            await CreateNotificationAsync(doctor.UserId, "Appointment Cancelled",
                $"Appointment with {patient.FirstName} {patient.LastName} on {appointment.AppointmentDate:yyyy-MM-dd} has been cancelled.",
                NotificationType.AppointmentCancelled);
        }

        return Ok(new { message = "Appointment cancelled successfully." });
    }

    // Medical History
    [HttpGet("medical-history")]
    public async Task<IActionResult> GetMedicalHistory()
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var history = await _context.MedicalHistory
            .Include(m => m.Doctor)
            .Where(m => m.PatientId == patient.Id)
            .OrderByDescending(m => m.VisitDate)
            .Select(m => new MedicalHistoryDto
            {
                Id = m.Id,
                PatientId = m.PatientId,
                PatientName = $"{patient.FirstName} {patient.LastName}",
                DoctorId = m.DoctorId,
                DoctorName = $"Dr. {m.Doctor.FirstName} {m.Doctor.LastName}",
                VisitDate = m.VisitDate,
                Diagnosis = m.Diagnosis,
                Treatment = m.Treatment,
                Prescription = m.Prescription,
                Notes = m.Notes,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync();

        return Ok(history);
    }

    [HttpGet("medical-history/{id}")]
    public async Task<IActionResult> GetMedicalRecord(int id)
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var record = await _context.MedicalHistory
            .Include(m => m.Doctor)
            .Where(m => m.Id == id && m.PatientId == patient.Id)
            .Select(m => new MedicalHistoryDto
            {
                Id = m.Id,
                PatientId = m.PatientId,
                PatientName = $"{patient.FirstName} {patient.LastName}",
                DoctorId = m.DoctorId,
                DoctorName = $"Dr. {m.Doctor.FirstName} {m.Doctor.LastName}",
                VisitDate = m.VisitDate,
                Diagnosis = m.Diagnosis,
                Treatment = m.Treatment,
                Prescription = m.Prescription,
                Notes = m.Notes,
                CreatedAt = m.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (record == null)
        {
            return NotFound("Medical record not found.");
        }

        return Ok(record);
    }

    [HttpPost("medical-history")]
    public async Task<IActionResult> AddMedicalRecord([FromBody] CreateMedicalHistoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var record = new MedicalHistory
        {
            PatientId = patient.Id,
            DoctorId = dto.PatientId, // In this case, patient can add their own notes
            VisitDate = dto.VisitDate,
            Diagnosis = dto.Diagnosis,
            Treatment = dto.Treatment,
            Prescription = dto.Prescription,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.MedicalHistory.Add(record);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Medical record added successfully.", id = record.Id });
    }

    [HttpPut("medical-history/{id}")]
    public async Task<IActionResult> UpdateMedicalRecord(int id, [FromBody] UpdateMedicalHistoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var record = await _context.MedicalHistory
            .FirstOrDefaultAsync(m => m.Id == id && m.PatientId == patient.Id);

        if (record == null)
        {
            return NotFound("Medical record not found.");
        }

        if (dto.VisitDate.HasValue)
            record.VisitDate = dto.VisitDate.Value;
        if (dto.Diagnosis != null)
            record.Diagnosis = dto.Diagnosis;
        if (dto.Treatment != null)
            record.Treatment = dto.Treatment;
        if (dto.Prescription != null)
            record.Prescription = dto.Prescription;
        if (dto.Notes != null)
            record.Notes = dto.Notes;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Medical record updated successfully." });
    }

    [HttpDelete("medical-history/{id}")]
    public async Task<IActionResult> DeleteMedicalRecord(int id)
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var record = await _context.MedicalHistory
            .FirstOrDefaultAsync(m => m.Id == id && m.PatientId == patient.Id);

        if (record == null)
        {
            return NotFound("Medical record not found.");
        }

        _context.MedicalHistory.Remove(record);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Medical record deleted successfully." });
    }

    // Reviews & Ratings
    [HttpPost("reviews")]
    public async Task<IActionResult> AddReview([FromBody] CreateReviewDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        // Check if review already exists
        var existingReview = await _context.Reviews
            .FirstOrDefaultAsync(r => r.PatientId == patient.Id && r.DoctorId == dto.DoctorId);
        if (existingReview != null)
        {
            return BadRequest("You have already reviewed this doctor. Use update endpoint to modify your review.");
        }

        var doctor = await _context.Doctors.FindAsync(dto.DoctorId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var review = new Review
        {
            PatientId = patient.Id,
            DoctorId = dto.DoctorId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Update doctor's average rating
        await UpdateDoctorRatingAsync(dto.DoctorId);

        // Create notification
        await CreateNotificationAsync(doctor.UserId, "New Review",
            $"You received a {dto.Rating}-star review from {patient.FirstName} {patient.LastName}",
            NotificationType.ReviewReceived);

        return Ok(new { message = "Review added successfully.", id = review.Id });
    }

    [HttpGet("reviews")]
    public async Task<IActionResult> GetMyReviews()
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var reviews = await _context.Reviews
            .Include(r => r.Doctor)
            .Where(r => r.PatientId == patient.Id)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                PatientId = r.PatientId,
                PatientName = $"{patient.FirstName} {patient.LastName}",
                DoctorId = r.DoctorId,
                DoctorName = $"Dr. {r.Doctor.FirstName} {r.Doctor.LastName}",
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(reviews);
    }

    [HttpPut("reviews/{id}")]
    public async Task<IActionResult> UpdateReview(int id, [FromBody] UpdateReviewDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id && r.PatientId == patient.Id);

        if (review == null)
        {
            return NotFound("Review not found.");
        }

        if (dto.Rating.HasValue)
            review.Rating = dto.Rating.Value;
        if (dto.Comment != null)
            review.Comment = dto.Comment;

        await _context.SaveChangesAsync();

        // Update doctor's average rating
        await UpdateDoctorRatingAsync(review.DoctorId);

        return Ok(new { message = "Review updated successfully." });
    }

    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var review = await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id && r.PatientId == patient.Id);

        if (review == null)
        {
            return NotFound("Review not found.");
        }

        var doctorId = review.DoctorId;
        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        // Update doctor's average rating
        await UpdateDoctorRatingAsync(doctorId);

        return Ok(new { message = "Review deleted successfully." });
    }

    // Get reviews for a specific doctor (public endpoint)
    [HttpGet("doctors/{doctorId}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDoctorReviews(int doctorId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var doctor = await _context.Doctors.FindAsync(doctorId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var totalCount = await _context.Reviews
            .CountAsync(r => r.DoctorId == doctorId);

        var reviews = await _context.Reviews
            .Include(r => r.Patient)
            .Where(r => r.DoctorId == doctorId)
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                PatientId = r.PatientId,
                PatientName = $"{r.Patient.FirstName} {r.Patient.LastName}",
                DoctorId = r.DoctorId,
                DoctorName = $"Dr. {doctor.FirstName} {doctor.LastName}",
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(new
        {
            Reviews = reviews,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            AverageRating = doctor.Rating
        });
    }

    // Get clinic details by ID (public endpoint)
    [HttpGet("clinics/{clinicId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetClinic(int clinicId)
    {
        var clinic = await _context.Clinics
            .Include(c => c.Doctor)
            .Include(c => c.OperatingHours)
            .Where(c => c.Id == clinicId)
            .Select(c => new
            {
                Id = c.Id,
                DoctorId = c.DoctorId,
                DoctorName = $"Dr. {c.Doctor.FirstName} {c.Doctor.LastName}",
                DoctorSpecialty = c.Doctor.Specialty,
                DoctorRating = c.Doctor.Rating,
                DoctorProfileImageUrl = c.Doctor.ProfileImageUrl,
                Name = c.Name,
                Address = c.Address,
                City = c.City,
                Country = c.Country,
                PhoneNumber = c.PhoneNumber,
                Email = c.Email,
                LocationEmbedCode = c.LocationEmbedCode,
                IsVerified = c.IsVerified,
                OperatingHours = c.OperatingHours.Select(oh => new
                {
                    Id = oh.Id,
                    DayOfWeek = oh.DayOfWeek,
                    StartTime = oh.StartTime,
                    EndTime = oh.EndTime,
                    IsClosed = oh.IsClosed
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        return Ok(clinic);
    }

    // Check if current patient has reviewed a doctor
    [HttpGet("reviews/doctor/{doctorId}")]
    public async Task<IActionResult> GetMyReviewForDoctor(int doctorId)
    {
        var userId = GetCurrentUserId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }

        var review = await _context.Reviews
            .Include(r => r.Doctor)
            .FirstOrDefaultAsync(r => r.PatientId == patient.Id && r.DoctorId == doctorId);

        if (review == null)
        {
            return NotFound("Review not found.");
        }

        return Ok(new ReviewDto
        {
            Id = review.Id,
            PatientId = review.PatientId,
            PatientName = $"{patient.FirstName} {patient.LastName}",
            DoctorId = review.DoctorId,
            DoctorName = $"Dr. {review.Doctor.FirstName} {review.Doctor.LastName}",
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        });
    }

    // Notifications
    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotifications([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userId = GetCurrentUserId();

        var totalCount = await _context.Notifications
            .CountAsync(n => n.UserId == userId);

        var notifications = await _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type.ToString(),
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();

        return Ok(new NotificationListResponseDto
        {
            Notifications = notifications,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpPut("notifications/{id}/read")]
    public async Task<IActionResult> MarkNotificationRead(int id)
    {
        var userId = GetCurrentUserId();
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (notification == null)
        {
            return NotFound("Notification not found.");
        }

        notification.IsRead = true;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Notification marked as read." });
    }

    [HttpDelete("notifications/{id}")]
    public async Task<IActionResult> DeleteNotification(int id)
    {
        var userId = GetCurrentUserId();
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (notification == null)
        {
            return NotFound("Notification not found.");
        }

        _context.Notifications.Remove(notification);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Notification deleted successfully." });
    }

    // Helper Methods
    private async Task CreateNotificationAsync(int userId, string title, string message, NotificationType type)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
    }

    private async Task UpdateDoctorRatingAsync(int doctorId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.DoctorId == doctorId)
            .ToListAsync();

        if (reviews.Any())
        {
            var averageRating = reviews.Average(r => r.Rating);
            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor != null)
            {
                doctor.Rating = (decimal)averageRating;
                await _context.SaveChangesAsync();
            }
        }
        else
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);
            if (doctor != null)
            {
                doctor.Rating = 0;
                await _context.SaveChangesAsync();
            }
        }
    }
}

