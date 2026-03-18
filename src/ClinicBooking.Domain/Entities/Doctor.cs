namespace ClinicBooking.Domain.Entities;

public class Doctor : Entity<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public int SpecialityId { get; set; }
    public Speciality? Speciality { get; set; }

    public int ClinicId { get; set; }
    public Clinic? Clinic { get; set; }

    public string? Image { get; set; }

    public ICollection<Appointment>? Appointments { get; set; }
}

