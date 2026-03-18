using ClinicBooking.Domain.Entities;

namespace ClinicBooking.Application.Interfaces.Persistence;

public interface IDoctorsRepository
{
    Task<List<Doctor>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
    Task<Doctor?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<Doctor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Doctor>> SearchByNameAsync(string searchLower, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string firstName, string lastName, int clinicId, int specialityId, CancellationToken cancellationToken = default);
    Task<bool> HasAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default);

    Task AddAsync(Doctor doctor, CancellationToken cancellationToken = default);
    void Update(Doctor doctor);
    void Remove(Doctor doctor);
}

