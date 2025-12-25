namespace CareConnect.Models;

public class Slot
{
    public int SlotId { get; set; }
    public int ClinicId { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool Disabled { get; set; } = false;
    public DateTime? DisabledDate { get; set; }

    // Navigation properties
    public Clinic Clinic { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

