using ClinicBooking.Application.Common;
using ClinicBooking.Application.Dtos;

namespace ClinicBooking.Application.Interfaces.Services;

public interface IDoctorsService
{
    Task<IReadOnlyList<DoctorDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<DoctorDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<DoctorDto>> CreateAsync(DoctorCreateDto dto, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int id, DoctorUpdateDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SearchDto>>> SearchAsync(string value, CancellationToken cancellationToken = default);
}

