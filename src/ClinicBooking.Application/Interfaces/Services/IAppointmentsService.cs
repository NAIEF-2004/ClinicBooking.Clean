using ClinicBooking.Application.Common;
using ClinicBooking.Application.Dtos;

namespace ClinicBooking.Application.Interfaces.Services;

public interface IAppointmentsService
{
    Task<IReadOnlyList<AppointmentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<AppointmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<AppointmentDto>> CreateAsync(AppointmentCreateDto dto, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int id, AppointmentUpdateDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

