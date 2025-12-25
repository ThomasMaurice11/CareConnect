namespace CareConnect.Models;

public class Clinic
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? LocationEmbedCode { get; set; } // For iframe/embedded location
    public bool IsVerified { get; set; } = false;

    // Navigation properties
    public Doctor Doctor { get; set; } = null!;
    public List<OperatingHours> OperatingHours { get; set; } = new(); // Keep for backward compatibility, but not used for slots
    public List<Appointment> Appointments { get; set; } = new();
    public List<Slot> Slots { get; set; } = new();
}

