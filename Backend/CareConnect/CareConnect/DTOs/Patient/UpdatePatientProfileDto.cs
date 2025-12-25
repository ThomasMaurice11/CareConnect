using System.ComponentModel.DataAnnotations;

namespace CareConnect.DTOs.Patient;

public class UpdatePatientProfileDto
{
    [StringLength(50)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    public string? LastName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }
}

