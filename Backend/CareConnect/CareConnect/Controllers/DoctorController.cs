using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CareConnect.Data;
using CareConnect.DTOs.Doctor;
using CareConnect.DTOs.Shared;
using CareConnect.Models;

namespace CareConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Doctor")]
public class DoctorController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public DoctorController(ApplicationDbContext context, IConfiguration configuration, IWebHostEnvironment environment)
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
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
        {
            return NotFound("Doctor profile not found.");
        }

        return Ok(new DoctorProfileDto
        {
            Id = doctor.Id,
            UserId = doctor.UserId,
            FirstName = doctor.FirstName,
            LastName = doctor.LastName,
            Specialty = doctor.Specialty,
            LicenseNumber = doctor.LicenseNumber,
            Bio = doctor.Bio,
            ProfileImageUrl = doctor.ProfileImageUrl,
            IsVerified = doctor.IsVerified,
            Rating = doctor.Rating
        });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateDoctorProfileDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
        {
            return NotFound("Doctor profile not found.");
        }

        if (!string.IsNullOrEmpty(dto.FirstName))
            doctor.FirstName = dto.FirstName;
        if (!string.IsNullOrEmpty(dto.LastName))
            doctor.LastName = dto.LastName;
        if (!string.IsNullOrEmpty(dto.Specialty))
            doctor.Specialty = dto.Specialty;
        if (dto.LicenseNumber != null)
            doctor.LicenseNumber = dto.LicenseNumber;
        if (dto.Bio != null)
            doctor.Bio = dto.Bio;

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
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor == null)
        {
            return NotFound("Doctor profile not found.");
        }

        // If no file provided, return current image URL or null
        if (file == null || file.Length == 0)
        {
            return Ok(new { imageUrl = doctor.ProfileImageUrl });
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
        if (!string.IsNullOrEmpty(doctor.ProfileImageUrl))
        {
            var oldImagePath = Path.Combine(_environment.WebRootPath, doctor.ProfileImageUrl.TrimStart('/'));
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
        doctor.ProfileImageUrl = $"/images/profiles/{fileName}";
        await _context.SaveChangesAsync();

        return Ok(new { imageUrl = doctor.ProfileImageUrl });
    }

    // Clinic Management
    [HttpPost("clinics")]
    public async Task<IActionResult> CreateClinic([FromBody] CreateClinicDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = new Clinic
        {
            DoctorId = doctor.Id,
            Name = dto.Name,
            Address = dto.Address,
            City = dto.City,
            Country = dto.Country,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            LocationEmbedCode = dto.LocationEmbedCode,
            IsVerified = false // Requires admin verification
        };

        _context.Clinics.Add(clinic);
        await _context.SaveChangesAsync();

        return Ok(new ClinicDto
        {
            Id = clinic.Id,
            DoctorId = clinic.DoctorId,
            Name = clinic.Name,
            Address = clinic.Address,
            City = clinic.City,
            Country = clinic.Country,
            PhoneNumber = clinic.PhoneNumber,
            Email = clinic.Email,
            LocationEmbedCode = clinic.LocationEmbedCode,
            IsVerified = clinic.IsVerified,
            OperatingHours = new List<OperatingHoursDto>()
        });
    }

    [HttpGet("clinics")]
    public async Task<IActionResult> GetMyClinics()
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinics = await _context.Clinics
            .Include(c => c.OperatingHours)
            .Where(c => c.DoctorId == doctor.Id)
            .Select(c => new ClinicDto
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
                OperatingHours = c.OperatingHours.Select(oh => new OperatingHoursDto
                {
                    Id = oh.Id,
                    DayOfWeek = oh.DayOfWeek,
                    StartTime = oh.StartTime,
                    EndTime = oh.EndTime,
                    IsClosed = oh.IsClosed
                }).ToList()
            })
            .ToListAsync();

        return Ok(clinics);
    }

    [HttpGet("clinics/{id}")]
    public async Task<IActionResult> GetClinic(int id)
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .Include(c => c.OperatingHours)
            .Where(c => c.Id == id && c.DoctorId == doctor.Id)
            .Select(c => new ClinicDto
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
                OperatingHours = c.OperatingHours.Select(oh => new OperatingHoursDto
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

    [HttpPut("clinics/{id}")]
    public async Task<IActionResult> UpdateClinic(int id, [FromBody] CreateClinicDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        clinic.Name = dto.Name;
        clinic.Address = dto.Address;
        clinic.City = dto.City;
        clinic.Country = dto.Country;
        clinic.PhoneNumber = dto.PhoneNumber;
        clinic.Email = dto.Email;
        clinic.LocationEmbedCode = dto.LocationEmbedCode;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Clinic updated successfully." });
    }

    [HttpDelete("clinics/{id}")]
    public async Task<IActionResult> DeleteClinic(int id)
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        _context.Clinics.Remove(clinic);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Clinic deleted successfully." });
    }

    // Slot Management - Simple time slots for any day
    [HttpGet("clinics/{id}/slots")]
    public async Task<IActionResult> GetSlots(int id)
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        var slots = await _context.Slots
            .Where(s => s.ClinicId == clinic.Id)
            .Select(s => new SlotDto
            {
                SlotId = s.SlotId,
                ClinicId = s.ClinicId,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                Disabled = s.Disabled,
                DisabledDate = s.DisabledDate
            })
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        return Ok(slots);
    }

    [HttpPost("clinics/{id}/slots")]
    public async Task<IActionResult> AddSlot(int id, [FromBody] CreateSlotDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        // Validate time range
        if (dto.EndTime <= dto.StartTime)
        {
            return BadRequest("End time must be after start time.");
        }

        // Check for overlapping slots
        var overlappingSlot = await _context.Slots
            .FirstOrDefaultAsync(s => s.ClinicId == clinic.Id && 
                                      !s.Disabled &&
                                      ((s.StartTime < dto.EndTime && s.EndTime > dto.StartTime)));

        if (overlappingSlot != null)
        {
            return BadRequest("A slot with overlapping time already exists.");
        }

        var slot = new Slot
        {
            ClinicId = clinic.Id,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Disabled = false
        };

        _context.Slots.Add(slot);
        await _context.SaveChangesAsync();

        return Ok(new SlotDto
        {
            SlotId = slot.SlotId,
            ClinicId = slot.ClinicId,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            Disabled = slot.Disabled,
            DisabledDate = slot.DisabledDate
        });
    }

    [HttpPut("clinics/{id}/slots/{slotId}")]
    public async Task<IActionResult> UpdateSlot(int id, int slotId, [FromBody] UpdateSlotDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        var slot = await _context.Slots
            .FirstOrDefaultAsync(s => s.SlotId == slotId && s.ClinicId == clinic.Id);

        if (slot == null)
        {
            return NotFound("Slot not found.");
        }

        // Check if slot has appointments
        var hasAppointments = await _context.Appointments
            .AnyAsync(a => a.SlotId == slotId);

        if (hasAppointments && (dto.StartTime.HasValue || dto.EndTime.HasValue))
        {
            return BadRequest("Cannot change time of a slot that has appointments. Disable it instead.");
        }

        // Validate time range if updating times
        if (dto.StartTime.HasValue && dto.EndTime.HasValue)
        {
            if (dto.EndTime.Value <= dto.StartTime.Value)
            {
                return BadRequest("End time must be after start time.");
            }

            // Check for overlapping slots (excluding current slot)
            var overlappingSlot = await _context.Slots
                .FirstOrDefaultAsync(s => s.ClinicId == clinic.Id && 
                                          s.SlotId != slotId &&
                                          !s.Disabled &&
                                          ((s.StartTime < dto.EndTime.Value && s.EndTime > dto.StartTime.Value)));

            if (overlappingSlot != null)
            {
                return BadRequest("A slot with overlapping time already exists.");
            }
        }

        // Update slot
        if (dto.StartTime.HasValue)
            slot.StartTime = dto.StartTime.Value;
        if (dto.EndTime.HasValue)
            slot.EndTime = dto.EndTime.Value;
        if (dto.Disabled.HasValue)
        {
            slot.Disabled = dto.Disabled.Value;
            if (dto.Disabled.Value)
                slot.DisabledDate = DateTime.UtcNow;
            else
                slot.DisabledDate = null;
        }

        await _context.SaveChangesAsync();

        return Ok(new SlotDto
        {
            SlotId = slot.SlotId,
            ClinicId = slot.ClinicId,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            Disabled = slot.Disabled,
            DisabledDate = slot.DisabledDate
        });
    }

    [HttpDelete("clinics/{id}/slots/{slotId}")]
    public async Task<IActionResult> DeleteSlot(int id, int slotId)
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        var slot = await _context.Slots
            .FirstOrDefaultAsync(s => s.SlotId == slotId && s.ClinicId == clinic.Id);

        if (slot == null)
        {
            return NotFound("Slot not found.");
        }

        // Check if slot has appointments
        var hasAppointments = await _context.Appointments
            .AnyAsync(a => a.SlotId == slotId);

        if (hasAppointments)
        {
            return BadRequest("Cannot delete a slot that has appointments. Disable it instead.");
        }

        _context.Slots.Remove(slot);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Slot deleted successfully." });
    }

    // Debug endpoint to check slots
    [HttpGet("clinics/{id}/debug-slots")]
    public async Task<IActionResult> DebugSlots(int id)
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var clinic = await _context.Clinics
            .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        var slots = await _context.Slots
            .Where(s => s.ClinicId == clinic.Id)
            .ToListAsync();

        var appointments = await _context.Appointments
            .Where(a => a.ClinicId == clinic.Id)
            .ToListAsync();

        return Ok(new
        {
            clinicId = clinic.Id,
            clinicName = clinic.Name,
            doctorId = doctor.Id,
            slotsCount = slots.Count,
            slots = slots.Select(s => new
            {
                slotId = s.SlotId,
                startTime = s.StartTime.ToString(@"hh\:mm\:ss"),
                endTime = s.EndTime.ToString(@"hh\:mm\:ss"),
                disabled = s.Disabled,
                disabledDate = s.DisabledDate,
                appointmentCount = appointments.Count(a => a.SlotId == s.SlotId)
            }).OrderBy(x => x.startTime)
        });
    }


    // Patient History Access
    [HttpGet("patients/{patientId}/history")]
    public async Task<IActionResult> GetPatientHistory(int patientId)
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        // Check if doctor has appointments with this patient
        var patient = await _context.Patients.FindAsync(patientId);
        if (patient == null)
        {
            return NotFound("Patient not found.");
        }
        var hasAppointments = await _context.Appointments
            .Include(a => a.Clinic)
            .AnyAsync(a => a.Clinic.DoctorId == doctor.Id && a.UserId == patient.UserId);

        if (!hasAppointments)
        {
            return Forbid("You can only view history of patients you have appointments with.");
        }

        var history = await _context.MedicalHistory
            .Include(m => m.Doctor)
            .Where(m => m.PatientId == patientId)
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

    // Dashboard
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = GetCurrentUserId();
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == userId);
        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var startOfMonth = new DateTime(today.Year, today.Month, 1);

        var totalAppointmentsToday = await _context.Appointments
            .Include(a => a.Clinic)
            .CountAsync(a => a.Clinic.DoctorId == doctor.Id && 
                           a.AppointmentDate.Date == today &&
                           a.Status != AppointmentStatus.Cancelled);

        var totalAppointmentsThisWeek = await _context.Appointments
            .Include(a => a.Clinic)
            .CountAsync(a => a.Clinic.DoctorId == doctor.Id &&
                           a.AppointmentDate >= startOfWeek &&
                           a.Status != AppointmentStatus.Cancelled);

        var totalAppointmentsThisMonth = await _context.Appointments
            .Include(a => a.Clinic)
            .CountAsync(a => a.Clinic.DoctorId == doctor.Id &&
                           a.AppointmentDate >= startOfMonth &&
                           a.Status != AppointmentStatus.Cancelled);

        var totalPatients = await _context.Appointments
            .Include(a => a.Clinic)
            .Where(a => a.Clinic.DoctorId == doctor.Id)
            .Select(a => a.UserId)
            .Distinct()
            .CountAsync();

        var upcomingAppointments = await _context.Appointments
            .Include(a => a.User)
            .ThenInclude(u => u.Patient)
            .Include(a => a.Clinic)
            .Include(a => a.Slot)
            .Where(a => a.Clinic.DoctorId == doctor.Id &&
                       a.AppointmentDate >= today &&
                       a.Status == AppointmentStatus.Confirmed)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.Slot.StartTime)
            .Take(10)
            .Select(a => new UpcomingAppointmentDto
            {
                Id = a.AppointmentId,
                PatientName = a.User.Patient != null ? $"{a.User.Patient.FirstName} {a.User.Patient.LastName}" : a.User.Username,
                AppointmentDate = a.AppointmentDate,
                StartTime = a.Slot.StartTime,
                ClinicName = a.Clinic.Name
            })
            .ToListAsync();

        return Ok(new DashboardDto
        {
            TotalAppointmentsToday = totalAppointmentsToday,
            TotalAppointmentsThisWeek = totalAppointmentsThisWeek,
            TotalAppointmentsThisMonth = totalAppointmentsThisMonth,
            TotalPatients = totalPatients,
            AverageRating = doctor.Rating,
            UpcomingAppointments = upcomingAppointments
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
}

