namespace ClinicBooking.Domain.Entities;

using System.ComponentModel.DataAnnotations;

public class Category : Entity<int>
{
    [Required(ErrorMessage = "Category name is required")]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<Appointment>? Appointments { get; set; }
}
