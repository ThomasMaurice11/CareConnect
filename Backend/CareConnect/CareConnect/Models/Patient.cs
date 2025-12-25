namespace CareConnect.Models;

public class Patient
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? ProfileImageUrl { get; set; } // Nullable - optional

    // Navigation properties
    public User User { get; set; } = null!;
    public List<MedicalHistory> MedicalHistory { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public List<Complaint> Complaints { get; set; } = new();
}

