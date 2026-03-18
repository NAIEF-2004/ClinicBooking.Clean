using ClinicBooking.Domain.Entities;

namespace ClinicBooking.Application.Interfaces.Persistence;

public interface IAppointmentsRepository
{
    Task<List<Appointment>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
    Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<Appointment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsPatientOverlapInClinicAsync(
        int patientId,
        int clinicId,
        DateTime startTime,
        DateTime endTime,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsDoctorOverlapAsync(
        int doctorId,
        DateTime startTime,
        DateTime endTime,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default);
    void Update(Appointment appointment);
    void Remove(Appointment appointment);
}

