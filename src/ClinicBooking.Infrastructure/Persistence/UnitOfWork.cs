using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using ClinicBooking.Infrastructure.Repositories;

namespace ClinicBooking.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext dbContext;

    public UnitOfWork(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
        Appointments = new AppointmentsRepository(dbContext);
        Patients = new PatientsRepository(dbContext);
        Doctors = new DoctorsRepository(dbContext);
        Clinics = new ClinicsRepository(dbContext);
        Categories = new CategoriesRepository(dbContext);
        Specialities = new SpecialitiesRepository(dbContext);
    }

    public IAppointmentsRepository Appointments { get; }
    public IPatientsRepository Patients { get; }
    public IDoctorsRepository Doctors { get; }

    public ILookupRepository<Clinic> Clinics { get; }
    public ILookupRepository<Category> Categories { get; }
    public ILookupRepository<Speciality> Specialities { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}

