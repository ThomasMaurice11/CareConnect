using System.ComponentModel.DataAnnotations;

namespace CareConnect.DTOs.Auth;

public class RegisterRequestDto
{
    [Required]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty; // Patient, Doctor, Admin

    // Patient/Doctor specific fields
    [StringLength(50)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    public string? LastName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    // Doctor specific fields
    [StringLength(100)]
    public string? Specialty { get; set; }

    [StringLength(50)]
    public string? LicenseNumber { get; set; }

    public string? Bio { get; set; }
}

