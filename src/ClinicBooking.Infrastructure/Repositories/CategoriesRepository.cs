using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using ClinicBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Infrastructure.Repositories;

public class CategoriesRepository(AppDbContext dbContext) : ILookupRepository<Category>
{
    public Task<List<Category>> ListAsync(CancellationToken cancellationToken = default) =>
        dbContext.Categories.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Categories.FindAsync([id], cancellationToken).AsTask();

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Categories.AnyAsync(c => c.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Categories.AsQueryable().Where(c => c.CategoryName == name);
        if (excludeId is not null)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }
        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Appointments.AnyAsync(a => a.CategoryId == id, cancellationToken);

    public Task AddAsync(Category entity, CancellationToken cancellationToken = default) =>
        dbContext.Categories.AddAsync(entity, cancellationToken).AsTask();

    public void Update(Category entity) => dbContext.Categories.Update(entity);

    public void Remove(Category entity) => dbContext.Categories.Remove(entity);
}

