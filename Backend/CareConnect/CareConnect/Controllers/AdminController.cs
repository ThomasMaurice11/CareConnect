using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CareConnect.Data;
using CareConnect.DTOs.Admin;
using CareConnect.DTOs.Shared;
using CareConnect.Models;

namespace CareConnect.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    // User Management
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] string? role, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _context.Users.AsQueryable();

        if (!string.IsNullOrEmpty(role))
        {
            query = query.Where(u => u.Role == role);
        }

        var totalCount = await query.CountAsync();

        var users = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserManagementDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                FirstName = u.Role == "Patient" ? u.Patient!.FirstName : 
                           u.Role == "Doctor" ? u.Doctor!.FirstName : null,
                LastName = u.Role == "Patient" ? u.Patient!.LastName :
                          u.Role == "Doctor" ? u.Doctor!.LastName : null
            })
            .ToListAsync();

        return Ok(new
        {
            users,
            totalCount,
            page,
            pageSize
        });
    }

    [HttpGet("users/{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _context.Users
            .Where(u => u.Id == id)
            .Select(u => new UserManagementDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                FirstName = u.Role == "Patient" ? u.Patient!.FirstName :
                           u.Role == "Doctor" ? u.Doctor!.FirstName : null,
                LastName = u.Role == "Patient" ? u.Patient!.LastName :
                          u.Role == "Doctor" ? u.Doctor!.LastName : null
            })
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return NotFound("User not found.");
        }

        return Ok(user);
    }

    [HttpPut("users/{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound("User not found.");
        }

        if (!string.IsNullOrEmpty(dto.Username))
            user.Username = dto.Username;
        if (!string.IsNullOrEmpty(dto.Email))
            user.Email = dto.Email;
        if (dto.IsActive.HasValue)
            user.IsActive = dto.IsActive.Value;

        await _context.SaveChangesAsync();
        return Ok(new { message = "User updated successfully." });
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound("User not found.");
        }

        user.IsActive = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "User deactivated successfully." });
    }

    [HttpPut("users/{id}/activate")]
    public async Task<IActionResult> ActivateUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return NotFound("User not found.");
        }

        user.IsActive = true;
        await _context.SaveChangesAsync();

        return Ok(new { message = "User activated successfully." });
    }

    // Doctor & Clinic Verification
    [HttpGet("doctors/pending")]
    public async Task<IActionResult> GetPendingDoctors()
    {
        var doctors = await _context.Doctors
            .Include(d => d.User)
            .Where(d => !d.IsVerified && d.User.IsActive)
            .Select(d => new
            {
                Id = d.Id,
                UserId = d.UserId,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Specialty = d.Specialty,
                LicenseNumber = d.LicenseNumber,
                Email = d.User.Email,
                CreatedAt = d.User.CreatedAt
            })
            .ToListAsync();

        return Ok(doctors);
    }

    [HttpPut("doctors/{id}/verify")]
    public async Task<IActionResult> VerifyDoctor(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null)
        {
            return NotFound("Doctor not found.");
        }

        doctor.IsVerified = true;
        await _context.SaveChangesAsync();

        // Create notification
        await CreateNotificationAsync(doctor.UserId, "Account Verified",
            "Your doctor account has been verified by admin.",
            NotificationType.DoctorVerified);

        return Ok(new { message = "Doctor verified successfully." });
    }

    [HttpGet("clinics/pending")]
    public async Task<IActionResult> GetPendingClinics()
    {
        var clinics = await _context.Clinics
            .Include(c => c.Doctor)
            .ThenInclude(d => d.User)
            .Where(c => !c.IsVerified && c.Doctor.User.IsActive)
            .Select(c => new
            {
                Id = c.Id,
                DoctorId = c.DoctorId,
                DoctorName = $"Dr. {c.Doctor.FirstName} {c.Doctor.LastName}",
                Name = c.Name,
                Address = c.Address,
                City = c.City,
                Country = c.Country,
                CreatedAt = c.Doctor.User.CreatedAt
            })
            .ToListAsync();

        return Ok(clinics);
    }

    [HttpPut("clinics/{id}/verify")]
    public async Task<IActionResult> VerifyClinic(int id)
    {
        var clinic = await _context.Clinics
            .Include(c => c.Doctor)
            .ThenInclude(d => d.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (clinic == null)
        {
            return NotFound("Clinic not found.");
        }

        clinic.IsVerified = true;
        await _context.SaveChangesAsync();

        // Create notification
        await CreateNotificationAsync(clinic.Doctor.UserId, "Clinic Verified",
            $"Your clinic '{clinic.Name}' has been verified by admin.",
            NotificationType.DoctorVerified);

        return Ok(new { message = "Clinic verified successfully." });
    }

    // Reports & Analytics
    [HttpGet("analytics")]
    public async Task<IActionResult> GetSystemAnalytics()
    {
        var totalUsers = await _context.Users.CountAsync(u => u.IsActive);
        var totalPatients = await _context.Users.CountAsync(u => u.Role == "Patient" && u.IsActive);
        var totalDoctors = await _context.Users.CountAsync(u => u.Role == "Doctor" && u.IsActive);
        var totalAppointments = await _context.Appointments.CountAsync();
        var activeClinics = await _context.Clinics.CountAsync(c => c.IsVerified);

        var popularSpecialties = await _context.Doctors
            .Where(d => d.User.IsActive && d.IsVerified)
            .GroupBy(d => d.Specialty)
            .Select(g => new SpecialtyCountDto
            {
                Specialty = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(s => s.Count)
            .Take(10)
            .ToListAsync();

        return Ok(new SystemAnalyticsDto
        {
            TotalUsers = totalUsers,
            TotalPatients = totalPatients,
            TotalDoctors = totalDoctors,
            TotalAppointments = totalAppointments,
            ActiveClinics = activeClinics,
            PopularSpecialties = popularSpecialties
        });
    }

    [HttpGet("reports/appointments")]
    public async Task<IActionResult> GetAppointmentReports([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
        var end = endDate ?? DateTime.UtcNow;

        var totalAppointments = await _context.Appointments
            .CountAsync(a => a.CreatedAt >= start && a.CreatedAt <= end);

        var confirmedAppointments = await _context.Appointments
            .CountAsync(a => a.CreatedAt >= start && a.CreatedAt <= end && a.Status == AppointmentStatus.Confirmed);

        var cancelledAppointments = await _context.Appointments
            .CountAsync(a => a.CreatedAt >= start && a.CreatedAt <= end && a.Status == AppointmentStatus.Cancelled);

        var completedAppointments = await _context.Appointments
            .CountAsync(a => a.CreatedAt >= start && a.CreatedAt <= end && a.Status == AppointmentStatus.Completed);

        return Ok(new AppointmentReportDto
        {
            StartDate = start,
            EndDate = end,
            TotalAppointments = totalAppointments,
            ConfirmedAppointments = confirmedAppointments,
            CancelledAppointments = cancelledAppointments,
            CompletedAppointments = completedAppointments
        });
    }

    [HttpGet("reports/users")]
    public async Task<IActionResult> GetUserReports([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
        var end = endDate ?? DateTime.UtcNow;

        var newUsers = await _context.Users
            .CountAsync(u => u.CreatedAt >= start && u.CreatedAt <= end);

        var newPatients = await _context.Users
            .CountAsync(u => u.Role == "Patient" && u.CreatedAt >= start && u.CreatedAt <= end);

        var newDoctors = await _context.Users
            .CountAsync(u => u.Role == "Doctor" && u.CreatedAt >= start && u.CreatedAt <= end);

        return Ok(new UserReportDto
        {
            StartDate = start,
            EndDate = end,
            NewUsers = newUsers,
            NewPatients = newPatients,
            NewDoctors = newDoctors
        });
    }

    // Complaint Management
    [HttpGet("complaints")]
    public async Task<IActionResult> GetComplaints([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _context.Complaints.AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<ComplaintStatus>(status, out var statusEnum))
        {
            query = query.Where(c => c.Status == statusEnum);
        }

        var totalCount = await query.CountAsync();

        var complaints = await query
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ComplaintDto
            {
                Id = c.Id,
                PatientId = c.PatientId,
                PatientName = c.Patient != null ? $"{c.Patient.FirstName} {c.Patient.LastName}" : null,
                DoctorId = c.DoctorId,
                DoctorName = c.Doctor != null ? $"Dr. {c.Doctor.FirstName} {c.Doctor.LastName}" : null,
                Subject = c.Subject,
                Description = c.Description,
                Status = c.Status.ToString(),
                CreatedAt = c.CreatedAt,
                ResolvedAt = c.ResolvedAt
            })
            .ToListAsync();

        return Ok(new
        {
            complaints,
            totalCount,
            page,
            pageSize
        });
    }

    [HttpGet("complaints/{id}")]
    public async Task<IActionResult> GetComplaint(int id)
    {
        var complaint = await _context.Complaints
            .Include(c => c.Patient)
            .Include(c => c.Doctor)
            .Where(c => c.Id == id)
            .Select(c => new ComplaintDto
            {
                Id = c.Id,
                PatientId = c.PatientId,
                PatientName = c.Patient != null ? $"{c.Patient.FirstName} {c.Patient.LastName}" : null,
                DoctorId = c.DoctorId,
                DoctorName = c.Doctor != null ? $"Dr. {c.Doctor.FirstName} {c.Doctor.LastName}" : null,
                Subject = c.Subject,
                Description = c.Description,
                Status = c.Status.ToString(),
                CreatedAt = c.CreatedAt,
                ResolvedAt = c.ResolvedAt
            })
            .FirstOrDefaultAsync();

        if (complaint == null)
        {
            return NotFound("Complaint not found.");
        }

        return Ok(complaint);
    }

    [HttpPost("complaints")]
    public async Task<IActionResult> CreateComplaint([FromBody] CreateComplaintDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var complaint = new Complaint
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            Subject = dto.Subject,
            Description = dto.Description,
            Status = ComplaintStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.Complaints.Add(complaint);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Complaint created successfully.", id = complaint.Id });
    }

    [HttpPut("complaints/{id}")]
    public async Task<IActionResult> UpdateComplaint(int id, [FromBody] UpdateComplaintDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint == null)
        {
            return NotFound("Complaint not found.");
        }

        if (!string.IsNullOrEmpty(dto.Subject))
            complaint.Subject = dto.Subject;
        if (!string.IsNullOrEmpty(dto.Description))
            complaint.Description = dto.Description;
        if (!string.IsNullOrEmpty(dto.Status) && Enum.TryParse<ComplaintStatus>(dto.Status, out var status))
            complaint.Status = status;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Complaint updated successfully." });
    }

    [HttpPut("complaints/{id}/resolve")]
    public async Task<IActionResult> ResolveComplaint(int id)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint == null)
        {
            return NotFound("Complaint not found.");
        }

        complaint.Status = ComplaintStatus.Resolved;
        complaint.ResolvedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Complaint resolved successfully." });
    }

    [HttpDelete("complaints/{id}")]
    public async Task<IActionResult> DeleteComplaint(int id)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint == null)
        {
            return NotFound("Complaint not found.");
        }

        _context.Complaints.Remove(complaint);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Complaint deleted successfully." });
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
}

