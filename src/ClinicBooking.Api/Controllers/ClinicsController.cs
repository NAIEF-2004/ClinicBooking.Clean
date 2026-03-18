using ClinicBooking.Api.Helper;
using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class ClinicsController(IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Clinic>>> GetClinics(CancellationToken cancellationToken)
    {
        var clinics = await unitOfWork.Clinics.ListAsync(cancellationToken);
        return Ok(clinics);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Clinic>> GetClinic(int id, CancellationToken cancellationToken)
    {
        var clinic = await unitOfWork.Clinics.GetByIdAsync(id, cancellationToken);
        if (clinic is null)
        {
            return NotFound($"Clinic with ID {id} not found");
        }

        return Ok(clinic);
    }

    [HttpPost]
    public async Task<ActionResult<Clinic>> AddClinic([FromBody] Clinic clinic, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (await unitOfWork.Clinics.NameExistsAsync(clinic.ClinicName, excludeId: null, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "This clinic already exists in the database"));
        }

        clinic.ClinicName = clinic.ClinicName.Trim();
        await unitOfWork.Clinics.AddAsync(clinic, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetClinic), new { id = clinic.Id }, clinic);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateClinic(int id, [FromBody] Clinic clinic, CancellationToken cancellationToken)
    {
        if (id != clinic.Id)
        {
            return BadRequest(new ResponseApi(400, "Mismatched clinic Id."));
        }

        if (await unitOfWork.Clinics.NameExistsAsync(clinic.ClinicName, excludeId: id, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "This clinic already exists."));
        }

        clinic.ClinicName = clinic.ClinicName.Trim();
        unitOfWork.Clinics.Update(clinic);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteClinic(int id, CancellationToken cancellationToken)
    {
        if (await unitOfWork.Clinics.IsInUseAsync(id, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "Cannot delete a clinic with scheduled appointments."));
        }

        var clinic = await unitOfWork.Clinics.GetByIdAsync(id, cancellationToken);
        if (clinic is null)
        {
            return NotFound($"Clinic with ID {id} not found");
        }

        unitOfWork.Clinics.Remove(clinic);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

