using ClinicBooking.Api.Helper;
using ClinicBooking.Application.Dtos;
using ClinicBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ClinicBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class PatientsController(IPatientsService patientsService, ILogger<PatientsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients(CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/Patients");
        var patients = await patientsService.GetAllAsync(cancellationToken);
        return Ok(patients);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientDto>> GetPatient(int id, CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/Patients/{Id}", id);
        var res = await patientsService.GetByIdAsync(id, cancellationToken);
        if (!res.Success || res.Value is null)
        {
            logger.LogWarning("Patient not found. Id={Id} Error={Error}", id, res.Error);
            return NotFound(new ResponseApi(404, res.Error));
        }

        return Ok(res.Value);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDto>> AddPatient([FromBody] PatientCreateDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            logger.LogWarning("Invalid patient create request");
            return BadRequest(ModelState);
        }

        logger.LogInformation("POST /api/Patients Email={Email}", dto.Email);
        var res = await patientsService.CreateAsync(dto, cancellationToken);
        if (!res.Success || res.Value is null)
        {
            logger.LogWarning("Failed to create patient Error={Error}", res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return CreatedAtAction(nameof(GetPatient), new { id = res.Value.Id }, res.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePatient(int id, [FromBody] PatientUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            logger.LogWarning("Invalid patient update request Id={Id}", id);
            return BadRequest(ModelState);
        }

        logger.LogInformation("PUT /api/Patients/{Id}", id);
        var res = await patientsService.UpdateAsync(id, dto, cancellationToken);
        if (!res.Success)
        {
            logger.LogWarning("Failed to update patient Id={Id} Error={Error}", id, res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePatient(int id, CancellationToken cancellationToken)
    {
        logger.LogInformation("DELETE /api/Patients/{Id}", id);
        var res = await patientsService.DeleteAsync(id, cancellationToken);
        if (!res.Success)
        {
            logger.LogWarning("Failed to delete patient Id={Id} Error={Error}", id, res.Error);
            return NotFound(new ResponseApi(404, res.Error));
        }

        return NoContent();
    }
}
