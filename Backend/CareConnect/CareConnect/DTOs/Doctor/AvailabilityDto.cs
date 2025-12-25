namespace CareConnect.DTOs.Doctor;

public class AvailabilityDto
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public int ClinicId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; }
    public int MaxBookings { get; set; }
}

public class CreateAvailabilityDto
{
    public int ClinicId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int MaxBookings { get; set; } = 1;
}

public class UpdateAvailabilityDto
{
    public DateTime? Date { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public bool? IsAvailable { get; set; }
    public int? MaxBookings { get; set; }
}

