using System.ComponentModel.DataAnnotations;

namespace CareConnect.DTOs.Doctor;

public class UpdateDoctorProfileDto
{
    [StringLength(50)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    public string? LastName { get; set; }

    [StringLength(100)]
    public string? Specialty { get; set; }

    [StringLength(50)]
    public string? LicenseNumber { get; set; }

    public string? Bio { get; set; }
}

