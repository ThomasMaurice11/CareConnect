namespace CareConnect.DTOs.Shared;

public class ReviewDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewDto
{
    public int DoctorId { get; set; }
    [System.ComponentModel.DataAnnotations.Range(1, 5)]
    public int Rating { get; set; }
    public string? Comment { get; set; }
}

public class UpdateReviewDto
{
    [System.ComponentModel.DataAnnotations.Range(1, 5)]
    public int? Rating { get; set; }
    public string? Comment { get; set; }
}

