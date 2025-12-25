namespace CareConnect.Models;

public class Doctor
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string? LicenseNumber { get; set; }
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; } // Nullable - optional
    public bool IsVerified { get; set; } = false;
    public decimal Rating { get; set; } = 0;

    // Navigation properties
    public User User { get; set; } = null!;
    public List<Clinic> Clinics { get; set; } = new();
    public List<Appointment> Appointments { get; set; } = new(); // Keep for backward compatibility
    public List<MedicalHistory> MedicalHistory { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public List<Complaint> Complaints { get; set; } = new();
}

