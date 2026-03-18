using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using ClinicBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Infrastructure.Repositories;

public class DoctorsRepository(AppDbContext dbContext) : IDoctorsRepository
{
    public Task<List<Doctor>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default) =>
        dbContext.Doctors
            .AsNoTracking()
            .Include(d => d.Speciality)
            .Include(d => d.Clinic)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Patient)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Clinic)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Category)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Doctor)
            .ToListAsync(cancellationToken);

    public Task<Doctor?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Doctors
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Include(d => d.Speciality)
            .Include(d => d.Clinic)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Patient)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Clinic)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Category)
            .Include(d => d.Appointments)!.ThenInclude(a => a.Doctor)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Doctor?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task<List<Doctor>> SearchByNameAsync(string searchLower, CancellationToken cancellationToken = default) =>
        dbContext.Doctors
            .AsNoTracking()
            .Where(d =>
                (d.FirstName != null && d.FirstName.ToLower().StartsWith(searchLower)) ||
                (d.LastName != null && d.LastName.ToLower().StartsWith(searchLower)))
            .Include(d => d.Clinic)
            .Include(d => d.Speciality)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(string firstName, string lastName, int clinicId, int specialityId, CancellationToken cancellationToken = default) =>
        dbContext.Doctors.AnyAsync(
            d => d.FirstName == firstName && d.LastName == lastName && d.ClinicId == clinicId && d.SpecialityId == specialityId,
            cancellationToken);

    public Task<bool> HasAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default) =>
        dbContext.Appointments.AnyAsync(a => a.DoctorId == doctorId, cancellationToken);

    public Task AddAsync(Doctor doctor, CancellationToken cancellationToken = default) =>
        dbContext.Doctors.AddAsync(doctor, cancellationToken).AsTask();

    public void Update(Doctor doctor) => dbContext.Doctors.Update(doctor);

    public void Remove(Doctor doctor) => dbContext.Doctors.Remove(doctor);
}

