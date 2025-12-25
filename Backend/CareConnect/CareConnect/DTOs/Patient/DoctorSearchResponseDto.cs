using CareConnect.DTOs.Doctor;

namespace CareConnect.DTOs.Patient;

public class DoctorSearchResponseDto
{
    public int Id { get; set; }
    public int UserId { get; set; } // Add UserId for chat functionality
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public decimal Rating { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsVerified { get; set; }
    public List<string> ClinicLocations { get; set; } = new();
    public List<ClinicDto> Clinics { get; set; } = new();
}

