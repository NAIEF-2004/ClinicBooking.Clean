namespace ClinicBooking.Domain.Entities;

using System.ComponentModel.DataAnnotations;

public class Speciality : Entity<int>
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    public ICollection<Doctor>? Doctors { get; set; }
}
