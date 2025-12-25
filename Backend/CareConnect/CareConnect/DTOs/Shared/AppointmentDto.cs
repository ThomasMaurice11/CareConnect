namespace CareConnect.DTOs.Shared;

public class AppointmentDto
{
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public int ClinicId { get; set; }
    public string ClinicName { get; set; } = string.Empty;
    public int SlotId { get; set; }
    public TimeSpan StartTime { get; set; } // From Slot
    public TimeSpan EndTime { get; set; } // From Slot
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? PatientNotes { get; set; }
    public string? DoctorNotes { get; set; }
    public string? PetName { get; set; }
    public string? Breed { get; set; }
    public string? PetType { get; set; }
    public string? ReasonForVisit { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAppointmentDto
{
    public int ClinicId { get; set; }
    public int SlotId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? PatientNotes { get; set; }
    public string? PetName { get; set; }
    public string? Breed { get; set; }
    public string? PetType { get; set; }
    public string? ReasonForVisit { get; set; }
}

public class UpdateAppointmentDto
{
    public DateTime? AppointmentDate { get; set; }
    public int? SlotId { get; set; }
    public string? PatientNotes { get; set; }
    public string? DoctorNotes { get; set; }
}

