using ClinicBooking.Api.Helper;
using ClinicBooking.Application.Dtos;
using ClinicBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ClinicBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class DoctorsController(IDoctorsService doctorsService, ILogger<DoctorsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorDto>>> GetDoctors(CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/Doctors");
        var doctors = await doctorsService.GetAllAsync(cancellationToken);
        return Ok(doctors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorDto>> GetDoctor(int id, CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/Doctors/{Id}", id);
        var res = await doctorsService.GetByIdAsync(id, cancellationToken);
        if (!res.Success || res.Value is null)
        {
            logger.LogWarning("Doctor not found. Id={Id} Error={Error}", id, res.Error);
            return NotFound(new ResponseApi(404, res.Error));
        }

        return Ok(res.Value);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorDto>> AddDoctor([FromBody] DoctorCreateDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            logger.LogWarning("Invalid doctor create request");
            return BadRequest(ModelState);
        }

        logger.LogInformation("POST /api/Doctors ClinicId={ClinicId} SpecialityId={SpecialityId}", dto.ClinicId, dto.SpecialityId);
        var res = await doctorsService.CreateAsync(dto, cancellationToken);
        if (!res.Success || res.Value is null)
        {
            logger.LogWarning("Failed to create doctor Error={Error}", res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return CreatedAtAction(nameof(GetDoctor), new { id = res.Value.Id }, res.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDoctor(int id, [FromBody] DoctorUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            logger.LogWarning("Invalid doctor update request Id={Id}", id);
            return BadRequest(ModelState);
        }

        logger.LogInformation("PUT /api/Doctors/{Id}", id);
        var res = await doctorsService.UpdateAsync(id, dto, cancellationToken);
        if (!res.Success)
        {
            logger.LogWarning("Failed to update doctor Id={Id} Error={Error}", id, res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDoctor(int id, CancellationToken cancellationToken)
    {
        logger.LogInformation("DELETE /api/Doctors/{Id}", id);
        var res = await doctorsService.DeleteAsync(id, cancellationToken);
        if (!res.Success)
        {
            logger.LogWarning("Failed to delete doctor Id={Id} Error={Error}", id, res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return NoContent();
    }

    [HttpGet("search/{value}")]
    public async Task<ActionResult<IEnumerable<SearchDto>>> GetDoctorByName(string value, CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/Doctors/search/{Value}", value);
        var res = await doctorsService.SearchAsync(value, cancellationToken);
        if (!res.Success || res.Value is null)
        {
            logger.LogWarning("Doctor search failed Value={Value} Error={Error}", value, res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return Ok(res.Value);
    }
}
