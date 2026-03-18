using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using ClinicBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Infrastructure.Repositories;

public class SpecialitiesRepository(AppDbContext dbContext) : ILookupRepository<Speciality>
{
    public Task<List<Speciality>> ListAsync(CancellationToken cancellationToken = default) =>
        dbContext.Specialities.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Speciality?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Specialities.FindAsync([id], cancellationToken).AsTask();

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Specialities.AnyAsync(s => s.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Specialities.AsQueryable().Where(s => s.Title == name);
        if (excludeId is not null)
        {
            query = query.Where(s => s.Id != excludeId.Value);
        }
        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Doctors.AnyAsync(d => d.SpecialityId == id, cancellationToken);

    public Task AddAsync(Speciality entity, CancellationToken cancellationToken = default) =>
        dbContext.Specialities.AddAsync(entity, cancellationToken).AsTask();

    public void Update(Speciality entity) => dbContext.Specialities.Update(entity);

    public void Remove(Speciality entity) => dbContext.Specialities.Remove(entity);
}

