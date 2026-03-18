using ClinicBooking.Application.Common;
using ClinicBooking.Application.Dtos;
using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Application.Interfaces.Services;
using ClinicBooking.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ClinicBooking.Application.Services;

public class PatientsService(IUnitOfWork unitOfWork, ILogger<PatientsService> logger) : IPatientsService
{
    public async Task<IReadOnlyList<PatientDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var patients = await unitOfWork.Patients.GetAllWithDetailsAsync(cancellationToken);
        return patients.Select(ToDto).ToList();
    }

    public async Task<Result<PatientDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var patient = await unitOfWork.Patients.GetByIdWithDetailsAsync(id, cancellationToken);
        return patient is null
            ? Result<PatientDto>.Fail("Patient not found")
            : Result<PatientDto>.Ok(ToDto(patient));
    }

    public async Task<Result<PatientDto>> CreateAsync(PatientCreateDto dto, CancellationToken cancellationToken = default)
    {
        var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();

        if (!string.IsNullOrWhiteSpace(email) &&
            await unitOfWork.Patients.EmailExistsAsync(email, excludePatientId: null, cancellationToken))
        {
            logger.LogWarning("Duplicate patient email Email={Email}", email);
            return Result<PatientDto>.Fail("Email already exists in the database");
        }

        var exists = await unitOfWork.Patients.ExistsAsync(
            dto.FirstName.Trim(),
            dto.LastName.Trim(),
            email,
            dto.DateOfBirth,
            cancellationToken);

        if (exists)
        {
            logger.LogWarning("Duplicate patient create FirstName={FirstName} LastName={LastName} Email={Email} Dob={Dob}", dto.FirstName, dto.LastName, email, dto.DateOfBirth);
            return Result<PatientDto>.Fail("This patient already exists in the database");
        }

        var patient = new Patient
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = email,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender
        };

        await unitOfWork.Patients.AddAsync(patient, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Patient created Id={Id} Email={Email}", patient.Id, patient.Email);

        var created = await unitOfWork.Patients.GetByIdWithDetailsAsync(patient.Id, cancellationToken);
        if (created is null)
        {
            return Result<PatientDto>.Fail("Failed to load created patient");
        }

        var res = ToDto(created);
        res.Religion = dto.Religion;
        return Result<PatientDto>.Ok(res);
    }

    public async Task<Result> UpdateAsync(int id, PatientUpdateDto dto, CancellationToken cancellationToken = default)
    {
        if (id != dto.Id)
        {
            logger.LogWarning("Mismatched patient Id route={RouteId} body={BodyId}", id, dto.Id);
            return Result.Fail("Mismatched patient Id.");
        }

        var patient = await unitOfWork.Patients.GetByIdAsync(id, cancellationToken);
        if (patient is null)
        {
            logger.LogWarning("Patient not found for update Id={Id}", id);
            return Result.Fail("Patient not found");
        }

        var email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        if (!string.IsNullOrWhiteSpace(email) &&
            await unitOfWork.Patients.EmailExistsAsync(email, excludePatientId: id, cancellationToken))
        {
            logger.LogWarning("Duplicate patient email on update Id={Id} Email={Email}", id, email);
            return Result.Fail("Email already exists in the database");
        }

        patient.FirstName = dto.FirstName.Trim();
        patient.LastName = dto.LastName.Trim();
        patient.Email = email;
        patient.DateOfBirth = dto.DateOfBirth;
        patient.Gender = dto.Gender;

        unitOfWork.Patients.Update(patient);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Patient updated Id={Id}", id);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var patient = await unitOfWork.Patients.GetByIdAsync(id, cancellationToken);
        if (patient is null)
        {
            logger.LogWarning("Patient not found for delete Id={Id}", id);
            return Result.Fail("Patient not found");
        }

        unitOfWork.Patients.Remove(patient);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Patient deleted Id={Id}", id);
        return Result.Ok();
    }

    private static PatientDto ToDto(Patient patient) =>
        new()
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            Email = patient.Email,
            DateOfBirth = patient.DateOfBirth,
            Gender = patient.Gender,
            PatientAppointments = patient.Appointments?.Select(a => new AppointmentDto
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
            }).ToList()
        };
}
