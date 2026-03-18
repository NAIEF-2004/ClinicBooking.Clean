namespace ClinicBooking.Application.Dtos;

public class AppointmentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string ClinicName { get; set; } = string.Empty;
    public int ClinicId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public int DoctorId { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }
}

