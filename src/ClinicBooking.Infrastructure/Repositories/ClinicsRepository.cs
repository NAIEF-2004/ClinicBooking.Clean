using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using ClinicBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Infrastructure.Repositories;

public class ClinicsRepository(AppDbContext dbContext) : ILookupRepository<Clinic>
{
    public Task<List<Clinic>> ListAsync(CancellationToken cancellationToken = default) =>
        dbContext.Clinics.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Clinic?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Clinics.FindAsync([id], cancellationToken).AsTask();

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Clinics.AnyAsync(c => c.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Clinics.AsQueryable().Where(c => c.ClinicName == name);
        if (excludeId is not null)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }
        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Appointments.AnyAsync(a => a.ClinicId == id, cancellationToken);

    public Task AddAsync(Clinic entity, CancellationToken cancellationToken = default) =>
        dbContext.Clinics.AddAsync(entity, cancellationToken).AsTask();

    public void Update(Clinic entity) => dbContext.Clinics.Update(entity);

    public void Remove(Clinic entity) => dbContext.Clinics.Remove(entity);
}

