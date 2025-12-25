namespace CareConnect.DTOs.Doctor;

public class ClinicDto
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? LocationEmbedCode { get; set; }
    public bool IsVerified { get; set; }
    public List<OperatingHoursDto> OperatingHours { get; set; } = new();
}

public class OperatingHoursDto
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsClosed { get; set; }
}

