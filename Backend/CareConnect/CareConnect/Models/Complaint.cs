namespace CareConnect.Models;

public enum ComplaintStatus
{
    Pending,
    InProgress,
    Resolved,
    Dismissed
}

public class Complaint
{
    public int Id { get; set; }
    public int? PatientId { get; set; }
    public int? DoctorId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    // Navigation properties
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
}

