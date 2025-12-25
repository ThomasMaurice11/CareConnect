namespace CareConnect.Models;

public class OperatingHours
{
    public int Id { get; set; }
    public int ClinicId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsClosed { get; set; } = false;

    // Navigation properties
    public Clinic Clinic { get; set; } = null!;
    public List<Slot> Slots { get; set; } = new();
}

