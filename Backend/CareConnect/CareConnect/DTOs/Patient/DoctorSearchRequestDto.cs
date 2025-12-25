namespace CareConnect.DTOs.Patient;

public class DoctorSearchRequestDto
{
    public string? Specialty { get; set; }
    public string? Location { get; set; } // City or Country
    public decimal? MinRating { get; set; }
    public DateTime? AvailableDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

