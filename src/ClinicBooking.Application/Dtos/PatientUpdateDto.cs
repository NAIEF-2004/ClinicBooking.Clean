using System.ComponentModel.DataAnnotations;

namespace ClinicBooking.Application.Dtos;

public class PatientUpdateDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last Name is required")]
    public string LastName { get; set; } = string.Empty;

    public string? Email { get; set; }

    [Required(ErrorMessage = "Date of Birth is required")]
    public DateTime DateOfBirth { get; set; }

    public string? Gender { get; set; }
    public string? Religion { get; set; }
}

