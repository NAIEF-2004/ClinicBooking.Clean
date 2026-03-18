namespace ClinicBooking.Application.Dtos;

public class SearchDto
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public string? ClinicName { get; set; }
    public string? Speciality { get; set; }
    public string? Image { get; set; }
}

