namespace CareConnect.DTOs.Admin;

public class ComplaintDto
{
    public int Id { get; set; }
    public int? PatientId { get; set; }
    public string? PatientName { get; set; }
    public int? DoctorId { get; set; }
    public string? DoctorName { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class CreateComplaintDto
{
    public int? PatientId { get; set; }
    public int? DoctorId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class UpdateComplaintDto
{
    public string? Subject { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
}

