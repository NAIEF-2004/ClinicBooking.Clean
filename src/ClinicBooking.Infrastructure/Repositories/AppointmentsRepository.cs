using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using ClinicBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Infrastructure.Repositories;

public class AppointmentsRepository(AppDbContext dbContext) : IAppointmentsRepository
{
    public Task<List<Appointment>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default) =>
        dbContext.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Clinic)
            .Include(a => a.Category)
            .ToListAsync(cancellationToken);

    public Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Appointments
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Clinic)
            .Include(a => a.Category)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Appointment?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<bool> ExistsPatientOverlapInClinicAsync(
        int patientId,
        int clinicId,
        DateTime startTime,
        DateTime endTime,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Appointments.AsQueryable()
            .Where(a => a.PatientId == patientId && a.ClinicId == clinicId);

        if (excludeAppointmentId is not null)
        {
            query = query.Where(a => a.Id != excludeAppointmentId.Value);
        }

        return query.AnyAsync(
            a => a.StartTime < endTime && a.StartTime.AddMinutes(a.DurationMinutes) > startTime,
            cancellationToken);
    }

    public Task<bool> ExistsDoctorOverlapAsync(
        int doctorId,
        DateTime startTime,
        DateTime endTime,
        int? excludeAppointmentId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Appointments.AsQueryable()
            .Where(a => a.DoctorId == doctorId);

        if (excludeAppointmentId is not null)
        {
            query = query.Where(a => a.Id != excludeAppointmentId.Value);
        }

        return query.AnyAsync(
            a => a.StartTime < endTime && a.StartTime.AddMinutes(a.DurationMinutes) > startTime,
            cancellationToken);
    }

    public Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default) =>
        dbContext.Appointments.AddAsync(appointment, cancellationToken).AsTask();

    public void Update(Appointment appointment) => dbContext.Appointments.Update(appointment);

    public void Remove(Appointment appointment) => dbContext.Appointments.Remove(appointment);
}

