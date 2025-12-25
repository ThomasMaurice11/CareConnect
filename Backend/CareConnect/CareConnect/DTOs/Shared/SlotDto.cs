namespace CareConnect.DTOs.Shared;

public class SlotDto
{
    public int SlotId { get; set; }
    public int ClinicId { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool Disabled { get; set; }
    public DateTime? DisabledDate { get; set; }
}

public class CreateSlotDto
{
    public int ClinicId { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
}

public class UpdateSlotDto
{
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public bool? Disabled { get; set; }
}

