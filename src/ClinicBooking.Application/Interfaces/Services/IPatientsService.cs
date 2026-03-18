using ClinicBooking.Application.Common;
using ClinicBooking.Application.Dtos;

namespace ClinicBooking.Application.Interfaces.Services;

public interface IPatientsService
{
    Task<IReadOnlyList<PatientDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<PatientDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<PatientDto>> CreateAsync(PatientCreateDto dto, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int id, PatientUpdateDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

