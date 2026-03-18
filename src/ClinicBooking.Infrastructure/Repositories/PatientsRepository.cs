using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using ClinicBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Infrastructure.Repositories;

public class PatientsRepository(AppDbContext dbContext) : IPatientsRepository
{
    public Task<List<Patient>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default) =>
        dbContext.Patients
            .AsNoTracking()
            .Include(p => p.Appointments)!.ThenInclude(a => a.Patient)
            .Include(p => p.Appointments)!.ThenInclude(a => a.Doctor)
            .Include(p => p.Appointments)!.ThenInclude(a => a.Clinic)
            .Include(p => p.Appointments)!.ThenInclude(a => a.Category)
            .ToListAsync(cancellationToken);

    public Task<Patient?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Patients
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Include(p => p.Appointments)!.ThenInclude(a => a.Patient)
            .Include(p => p.Appointments)!.ThenInclude(a => a.Doctor)
            .Include(p => p.Appointments)!.ThenInclude(a => a.Clinic)
            .Include(p => p.Appointments)!.ThenInclude(a => a.Category)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Patient?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? excludePatientId = null, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Patients.AsQueryable().Where(p => p.Email == email && p.Email != null);
        if (excludePatientId is not null)
        {
            query = query.Where(p => p.Id != excludePatientId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(string firstName, string lastName, string? email, DateTime dob, CancellationToken cancellationToken = default) =>
        dbContext.Patients.AnyAsync(
            p => p.FirstName == firstName && p.LastName == lastName && p.Email == email && p.DateOfBirth == dob,
            cancellationToken);

    public Task AddAsync(Patient patient, CancellationToken cancellationToken = default) =>
        dbContext.Patients.AddAsync(patient, cancellationToken).AsTask();

    public void Update(Patient patient) => dbContext.Patients.Update(patient);

    public void Remove(Patient patient) => dbContext.Patients.Remove(patient);
}

