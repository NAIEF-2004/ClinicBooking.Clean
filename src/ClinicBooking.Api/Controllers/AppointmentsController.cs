using ClinicBooking.Api.Helper;
using ClinicBooking.Application.Dtos;
using ClinicBooking.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ClinicBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class AppointmentsController(IAppointmentsService appointmentsService, ILogger<AppointmentsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments(CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/Appointments");
        var appointments = await appointmentsService.GetAllAsync(cancellationToken);
        return Ok(appointments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentDto>> GetAppointment(int id, CancellationToken cancellationToken)
    {
        logger.LogInformation("GET /api/Appointments/{Id}", id);
        var res = await appointmentsService.GetByIdAsync(id, cancellationToken);
        if (!res.Success || res.Value is null)
        {
            logger.LogWarning("Appointment not found. Id={Id} Error={Error}", id, res.Error);
            return NotFound(new ResponseApi(404, res.Error));
        }

        return Ok(res.Value);
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentDto>> AddAppointment([FromBody] AppointmentCreateDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            logger.LogWarning("Invalid appointment create request");
            return BadRequest(ModelState);
        }

        logger.LogInformation("POST /api/Appointments PatientId={PatientId} DoctorId={DoctorId} ClinicId={ClinicId} StartTime={StartTime}", dto.PatientId, dto.DoctorId, dto.ClinicId, dto.StartTime);
        var res = await appointmentsService.CreateAsync(dto, cancellationToken);
        if (!res.Success || res.Value is null)
        {
            logger.LogWarning("Failed to create appointment Error={Error}", res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return CreatedAtAction(nameof(GetAppointment), new { id = res.Value.Id }, res.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAppointment(int id, [FromBody] AppointmentUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            logger.LogWarning("Invalid appointment update request Id={Id}", id);
            return BadRequest(ModelState);
        }

        logger.LogInformation("PUT /api/Appointments/{Id}", id);
        var res = await appointmentsService.UpdateAsync(id, dto, cancellationToken);
        if (!res.Success)
        {
            logger.LogWarning("Failed to update appointment Id={Id} Error={Error}", id, res.Error);
            return BadRequest(new ResponseApi(400, res.Error));
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAppointment(int id, CancellationToken cancellationToken)
    {
        logger.LogInformation("DELETE /api/Appointments/{Id}", id);
        var res = await appointmentsService.DeleteAsync(id, cancellationToken);
        if (!res.Success)
        {
            logger.LogWarning("Failed to delete appointment Id={Id} Error={Error}", id, res.Error);
            return NotFound(new ResponseApi(404, res.Error));
        }

        return NoContent();
    }
}
