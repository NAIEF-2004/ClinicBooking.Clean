namespace ClinicBooking.Domain.Entities;

using System.ComponentModel.DataAnnotations;

public class Clinic : Entity<int>
{
    [Required(ErrorMessage = "Clinic name is required")]
    public string ClinicName { get; set; } = string.Empty;

    public ICollection<Doctor>? Doctors { get; set; }
    public ICollection<Appointment>? Appointments { get; set; }
}
