using System.ComponentModel.DataAnnotations;

namespace ClinicBooking.Application.Dtos;

public class AppointmentCreateDto
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    [Required]
    public int PatientId { get; set; }

    [Required]
    public int ClinicId { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int DoctorId { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Range(30, 45, ErrorMessage = "Duration must be between 30 and 45 minutes")]
    public int DurationMinutes { get; set; }
}

