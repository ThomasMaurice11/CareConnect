namespace CareConnect.DTOs.Admin;

public class SystemAnalyticsDto
{
    public int TotalUsers { get; set; }
    public int TotalPatients { get; set; }
    public int TotalDoctors { get; set; }
    public int TotalAppointments { get; set; }
    public int ActiveClinics { get; set; }
    public List<SpecialtyCountDto> PopularSpecialties { get; set; } = new();
}

public class SpecialtyCountDto
{
    public string Specialty { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class AppointmentReportDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalAppointments { get; set; }
    public int ConfirmedAppointments { get; set; }
    public int CancelledAppointments { get; set; }
    public int CompletedAppointments { get; set; }
}

public class UserReportDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int NewUsers { get; set; }
    public int NewPatients { get; set; }
    public int NewDoctors { get; set; }
}

