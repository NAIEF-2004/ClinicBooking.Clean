using ClinicBooking.Domain.Entities;

namespace ClinicBooking.Application.Interfaces.Persistence;

public interface IUnitOfWork
{
    IAppointmentsRepository Appointments { get; }
    IPatientsRepository Patients { get; }
    IDoctorsRepository Doctors { get; }

    ILookupRepository<Clinic> Clinics { get; }
    ILookupRepository<Category> Categories { get; }
    ILookupRepository<Speciality> Specialities { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

