namespace ClinicBooking.Domain.Entities;

public class Appointment : Entity<int>
{
    public string Title { get; set; } = string.Empty;

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public int ClinicId { get; set; }
    public Clinic? Clinic { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }
}

