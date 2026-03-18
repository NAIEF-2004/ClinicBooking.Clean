using ClinicBooking.Application.Common;
using ClinicBooking.Application.Dtos;
using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Application.Interfaces.Services;
using ClinicBooking.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace ClinicBooking.Application.Services;

public class AppointmentsService(IUnitOfWork unitOfWork, ILogger<AppointmentsService> logger) : IAppointmentsService
{
    public async Task<IReadOnlyList<AppointmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var appointments = await unitOfWork.Appointments.GetAllWithDetailsAsync(cancellationToken);
        return appointments.Select(ToDto).ToList();
    }

    public async Task<Result<AppointmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var appointment = await unitOfWork.Appointments.GetByIdWithDetailsAsync(id, cancellationToken);
        return appointment is null
            ? Result<AppointmentDto>.Fail("Appointment not found")
            : Result<AppointmentDto>.Ok(ToDto(appointment));
    }

    public async Task<Result<AppointmentDto>> CreateAsync(AppointmentCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.StartTime < DateTime.UtcNow)
        {
            logger.LogWarning("Rejected appointment in the past PatientId={PatientId} DoctorId={DoctorId} StartTime={StartTime}", dto.PatientId, dto.DoctorId, dto.StartTime);
            return Result<AppointmentDto>.Fail("You cannot book an appointment in the past");
        }

        var endTime = dto.StartTime.AddMinutes(dto.DurationMinutes);

        if (!await unitOfWork.Categories.ExistsAsync(dto.CategoryId, cancellationToken))
        {
            logger.LogWarning("Category not found CategoryId={CategoryId}", dto.CategoryId);
            return Result<AppointmentDto>.Fail($"The category with id {dto.CategoryId} does not exists in the database.");
        }

        if (!await unitOfWork.Clinics.ExistsAsync(dto.ClinicId, cancellationToken))
        {
            logger.LogWarning("Clinic not found ClinicId={ClinicId}", dto.ClinicId);
            return Result<AppointmentDto>.Fail($"The clinic with id {dto.ClinicId} does not exists in the database.");
        }

        if (await unitOfWork.Patients.GetByIdAsync(dto.PatientId, cancellationToken) is null)
        {
            logger.LogWarning("Patient not found PatientId={PatientId}", dto.PatientId);
            return Result<AppointmentDto>.Fail($"The patient with id {dto.PatientId} does not exists in the database.");
        }

        if (await unitOfWork.Doctors.GetByIdAsync(dto.DoctorId, cancellationToken) is null)
        {
            logger.LogWarning("Doctor not found DoctorId={DoctorId}", dto.DoctorId);
            return Result<AppointmentDto>.Fail($"The doctor with id {dto.DoctorId} does not exists in the database.");
        }

        var patientOverlap = await unitOfWork.Appointments.ExistsPatientOverlapInClinicAsync(
            dto.PatientId,
            dto.ClinicId,
            dto.StartTime,
            endTime,
            excludeAppointmentId: null,
            cancellationToken);

        if (patientOverlap)
        {
            logger.LogWarning("Patient overlap detected PatientId={PatientId} ClinicId={ClinicId} StartTime={StartTime} EndTime={EndTime}", dto.PatientId, dto.ClinicId, dto.StartTime, endTime);
            return Result<AppointmentDto>.Fail("A patient cannot have 2 appointments at the same time in this clinic.");
        }

        var doctorOverlap = await unitOfWork.Appointments.ExistsDoctorOverlapAsync(
            dto.DoctorId,
            dto.StartTime,
            endTime,
            excludeAppointmentId: null,
            cancellationToken);

        if (doctorOverlap)
        {
            logger.LogWarning("Doctor overlap detected DoctorId={DoctorId} StartTime={StartTime} EndTime={EndTime}", dto.DoctorId, dto.StartTime, endTime);
            return Result<AppointmentDto>.Fail("This time is already booked by another patient.");
        }

        var appointment = new Appointment
        {
            Title = dto.Title.Trim(),
            PatientId = dto.PatientId,
            ClinicId = dto.ClinicId,
            CategoryId = dto.CategoryId,
            DoctorId = dto.DoctorId,
            StartTime = dto.StartTime,
            DurationMinutes = dto.DurationMinutes
        };

        await unitOfWork.Appointments.AddAsync(appointment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Appointment created Id={Id} PatientId={PatientId} DoctorId={DoctorId} ClinicId={ClinicId} StartTime={StartTime}", appointment.Id, appointment.PatientId, appointment.DoctorId, appointment.ClinicId, appointment.StartTime);

        var created = await unitOfWork.Appointments.GetByIdWithDetailsAsync(appointment.Id, cancellationToken);
        return created is null
            ? Result<AppointmentDto>.Fail("Failed to load created appointment")
            : Result<AppointmentDto>.Ok(ToDto(created));
    }

    public async Task<Result> UpdateAsync(int id, AppointmentUpdateDto dto, CancellationToken cancellationToken = default)
    {
        if (id != dto.Id)
        {
            logger.LogWarning("Mismatched appointment Id route={RouteId} body={BodyId}", id, dto.Id);
            return Result.Fail("Mismatched appointment Id.");
        }

        if (dto.StartTime < DateTime.UtcNow)
        {
            logger.LogWarning("Rejected appointment update in the past Id={Id} StartTime={StartTime}", id, dto.StartTime);
            return Result.Fail("You cannot book an appointment in the past");
        }

        var appointment = await unitOfWork.Appointments.GetByIdAsync(id, cancellationToken);
        if (appointment is null)
        {
            logger.LogWarning("Appointment not found for update Id={Id}", id);
            return Result.Fail("Appointment not found");
        }

        var endTime = dto.StartTime.AddMinutes(dto.DurationMinutes);

        var patientOverlap = await unitOfWork.Appointments.ExistsPatientOverlapInClinicAsync(
            dto.PatientId,
            dto.ClinicId,
            dto.StartTime,
            endTime,
            excludeAppointmentId: id,
            cancellationToken);

        if (patientOverlap)
        {
            logger.LogWarning("Patient overlap detected for update Id={Id} PatientId={PatientId} ClinicId={ClinicId}", id, dto.PatientId, dto.ClinicId);
            return Result.Fail("A patient cannot have 2 appointments at the same time in this clinic.");
        }

        var doctorOverlap = await unitOfWork.Appointments.ExistsDoctorOverlapAsync(
            dto.DoctorId,
            dto.StartTime,
            endTime,
            excludeAppointmentId: id,
            cancellationToken);

        if (doctorOverlap)
        {
            logger.LogWarning("Doctor overlap detected for update Id={Id} DoctorId={DoctorId}", id, dto.DoctorId);
            return Result.Fail("This time is already booked by another patient.");
        }

        appointment.Title = dto.Title.Trim();
        appointment.PatientId = dto.PatientId;
        appointment.ClinicId = dto.ClinicId;
        appointment.CategoryId = dto.CategoryId;
        appointment.DoctorId = dto.DoctorId;
        appointment.StartTime = dto.StartTime;
        appointment.DurationMinutes = dto.DurationMinutes;

        unitOfWork.Appointments.Update(appointment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Appointment updated Id={Id}", id);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var appointment = await unitOfWork.Appointments.GetByIdAsync(id, cancellationToken);
        if (appointment is null)
        {
            logger.LogWarning("Appointment not found for delete Id={Id}", id);
            return Result.Fail("Appointment not found");
        }

        unitOfWork.Appointments.Remove(appointment);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Appointment deleted Id={Id}", id);
        return Result.Ok();
    }

    private static AppointmentDto ToDto(Appointment appointment) =>
        new()
        {
            Id = appointment.Id,
            Title = appointment.Title,
            PatientName = $"{appointment.Patient?.FirstName} {appointment.Patient?.LastName}".Trim(),
            PatientId = appointment.PatientId,
            ClinicName = appointment.Clinic?.ClinicName ?? string.Empty,
            ClinicId = appointment.ClinicId,
            CategoryName = appointment.Category?.CategoryName ?? string.Empty,
            CategoryId = appointment.CategoryId,
            DoctorName = $"{appointment.Doctor?.FirstName} {appointment.Doctor?.LastName}".Trim(),
            DoctorId = appointment.DoctorId,
            StartTime = appointment.StartTime,
            DurationMinutes = appointment.DurationMinutes
        };
}
