namespace CareConnect.DTOs.Doctor;

public class DashboardDto
{
    public int TotalAppointmentsToday { get; set; }
    public int TotalAppointmentsThisWeek { get; set; }
    public int TotalAppointmentsThisMonth { get; set; }
    public int TotalPatients { get; set; }
    public decimal AverageRating { get; set; }
    public List<UpcomingAppointmentDto> UpcomingAppointments { get; set; } = new();
}

public class UpcomingAppointmentDto
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string ClinicName { get; set; } = string.Empty;
}

