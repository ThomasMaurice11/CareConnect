namespace CareConnect.Models;

public enum AppointmentStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Completed
}

public class Appointment
{
    public int AppointmentId { get; set; }
    public int ClinicId { get; set; }
    public int UserId { get; set; } // Patient UserId (references User.Id)
    public int SlotId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? PatientNotes { get; set; }
    public string? DoctorNotes { get; set; }
    public string? PetName { get; set; }
    public string? Breed { get; set; }
    public string? PetType { get; set; }
    public string? ReasonForVisit { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Confirmed;

    // Navigation properties
    public Clinic Clinic { get; set; } = null!;
    public User User { get; set; } = null!; // Patient
    public Slot Slot { get; set; } = null!;
}

