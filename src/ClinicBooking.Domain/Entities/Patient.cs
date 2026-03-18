namespace ClinicBooking.Domain.Entities;

public class Patient : Entity<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string? Gender { get; set; }

    public ICollection<Appointment>? Appointments { get; set; }
}

