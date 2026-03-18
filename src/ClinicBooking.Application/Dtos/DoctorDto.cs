namespace ClinicBooking.Application.Dtos;

public class DoctorDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Speciality { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public int ClinicId { get; set; }
    public string? Image { get; set; }
    public List<AppointmentDto> DoctorAppointments { get; set; } = [];
}

