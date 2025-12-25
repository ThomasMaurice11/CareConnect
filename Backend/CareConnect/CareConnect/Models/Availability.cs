namespace CareConnect.Models;

public class Availability
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public int ClinicId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int MaxBookings { get; set; } = 1;

    // Navigation properties
    public Doctor Doctor { get; set; } = null!;
    public Clinic Clinic { get; set; } = null!;
}

