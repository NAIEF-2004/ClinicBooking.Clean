using ClinicBooking.Application.Common;
using ClinicBooking.Application.Dtos;
using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Application.Interfaces.Services;
using ClinicBooking.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ClinicBooking.Application.Services;

public class DoctorsService(IUnitOfWork unitOfWork, ILogger<DoctorsService> logger) : IDoctorsService
{
    public async Task<IReadOnlyList<DoctorDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var doctors = await unitOfWork.Doctors.GetAllWithDetailsAsync(cancellationToken);
        return doctors.Select(ToDto).ToList();
    }

    public async Task<Result<DoctorDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var doctor = await unitOfWork.Doctors.GetByIdWithDetailsAsync(id, cancellationToken);
        return doctor is null
            ? Result<DoctorDto>.Fail("Doctor not found")
            : Result<DoctorDto>.Ok(ToDto(doctor));
    }

    public async Task<Result<DoctorDto>> CreateAsync(DoctorCreateDto dto, CancellationToken cancellationToken = default)
    {
        var exists = await unitOfWork.Doctors.ExistsAsync(
            dto.FirstName.Trim(),
            dto.LastName.Trim(),
            dto.ClinicId,
            dto.SpecialityId,
            cancellationToken);

        if (exists)
        {
            logger.LogWarning("Duplicate doctor create FirstName={FirstName} LastName={LastName} ClinicId={ClinicId} SpecialityId={SpecialityId}", dto.FirstName, dto.LastName, dto.ClinicId, dto.SpecialityId);
            return Result<DoctorDto>.Fail("This doctor already exists in the database");
        }

        var doctor = new Doctor
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            ClinicId = dto.ClinicId,
            SpecialityId = dto.SpecialityId,
            Image = dto.Image
        };

        await unitOfWork.Doctors.AddAsync(doctor, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Doctor created Id={Id} ClinicId={ClinicId} SpecialityId={SpecialityId}", doctor.Id, doctor.ClinicId, doctor.SpecialityId);

        var created = await unitOfWork.Doctors.GetByIdWithDetailsAsync(doctor.Id, cancellationToken);
        return created is null
            ? Result<DoctorDto>.Fail("Failed to load created doctor")
            : Result<DoctorDto>.Ok(ToDto(created));
    }

    public async Task<Result> UpdateAsync(int id, DoctorUpdateDto dto, CancellationToken cancellationToken = default)
    {
        if (id != dto.Id)
        {
            logger.LogWarning("Mismatched doctor Id route={RouteId} body={BodyId}", id, dto.Id);
            return Result.Fail("Mismatched doctor Id.");
        }

        var doctor = await unitOfWork.Doctors.GetByIdAsync(id, cancellationToken);
        if (doctor is null)
        {
            logger.LogWarning("Doctor not found for update Id={Id}", id);
            return Result.Fail("Doctor not found");
        }

        doctor.FirstName = dto.FirstName.Trim();
        doctor.LastName = dto.LastName.Trim();
        doctor.SpecialityId = dto.SpecialityId;
        doctor.ClinicId = dto.ClinicId;
        doctor.Image = dto.Image;

        unitOfWork.Doctors.Update(doctor);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Doctor updated Id={Id}", id);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (await unitOfWork.Doctors.HasAppointmentsAsync(id, cancellationToken))
        {
            logger.LogWarning("Attempted to delete doctor with appointments Id={Id}", id);
            return Result.Fail("Cannot delete a doctor with scheduled appointments");
        }

        var doctor = await unitOfWork.Doctors.GetByIdAsync(id, cancellationToken);
        if (doctor is null)
        {
            logger.LogWarning("Doctor not found for delete Id={Id}", id);
            return Result.Fail("Doctor not found");
        }

        unitOfWork.Doctors.Remove(doctor);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Doctor deleted Id={Id}", id);
        return Result.Ok();
    }

    public async Task<Result<IReadOnlyList<SearchDto>>> SearchAsync(string value, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            logger.LogWarning("Doctor search called with empty value");
            return Result<IReadOnlyList<SearchDto>>.Fail("Search value cannot be empty or null");
        }

        var searchLower = value.Trim().ToLowerInvariant();
        var doctors = await unitOfWork.Doctors.SearchByNameAsync(searchLower, cancellationToken);

        if (doctors.Count == 0)
        {
            logger.LogInformation("Doctor search returned 0 results Value={Value}", value);
            return Result<IReadOnlyList<SearchDto>>.Fail("No doctors match the search criteria");
        }

        var dtos = doctors.Select(d => new SearchDto
        {
            Id = d.Id,
            FullName = $"{d.FirstName} {d.LastName}".Trim(),
            ClinicName = d.Clinic?.ClinicName,
            Speciality = d.Speciality?.Title,
            Image = d.Image
        }).ToList();

        return Result<IReadOnlyList<SearchDto>>.Ok(dtos);
    }

    private static DoctorDto ToDto(Doctor doctor) =>
        new()
        {
            Id = doctor.Id,
            FullName = $"{doctor.FirstName} {doctor.LastName}".Trim(),
            Speciality = doctor.Speciality?.Title ?? string.Empty,
            ClinicName = doctor.Clinic?.ClinicName ?? string.Empty,
            ClinicId = doctor.ClinicId,
            Image = doctor.Image,
            DoctorAppointments = doctor.Appointments?.Select(a => new AppointmentDto
            {
                Id = a.Id,
                Title = a.Title,
                PatientName = $"{a.Patient?.FirstName} {a.Patient?.LastName}".Trim(),
                PatientId = a.PatientId,
                ClinicName = a.Clinic?.ClinicName ?? string.Empty,
                ClinicId = a.ClinicId,
                CategoryName = a.Category?.CategoryName ?? string.Empty,
                CategoryId = a.CategoryId,
                DoctorName = $"{a.Doctor?.FirstName} {a.Doctor?.LastName}".Trim(),
                DoctorId = a.DoctorId,
                StartTime = a.StartTime,
                DurationMinutes = a.DurationMinutes
            }).ToList() ?? []
        };
}
