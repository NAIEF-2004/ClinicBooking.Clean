namespace ClinicBooking.Application.Dtos;

public class PatientDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Religion { get; set; }
    public List<AppointmentDto>? PatientAppointments { get; set; }
}

