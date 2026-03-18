using ClinicBooking.Domain.Entities;

namespace ClinicBooking.Application.Interfaces.Persistence;

public interface IPatientsRepository
{
    Task<List<Patient>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
    Task<Patient?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<Patient?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string email, int? excludePatientId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string firstName, string lastName, string? email, DateTime dob, CancellationToken cancellationToken = default);

    Task AddAsync(Patient patient, CancellationToken cancellationToken = default);
    void Update(Patient patient);
    void Remove(Patient patient);
}

