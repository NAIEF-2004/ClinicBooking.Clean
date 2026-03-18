using ClinicBooking.Api.Helper;
using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class SpecialitiesController(IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Speciality>>> GetSpecialities(CancellationToken cancellationToken)
    {
        var specialities = await unitOfWork.Specialities.ListAsync(cancellationToken);
        return Ok(specialities);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Speciality>> GetSpeciality(int id, CancellationToken cancellationToken)
    {
        var speciality = await unitOfWork.Specialities.GetByIdAsync(id, cancellationToken);
        if (speciality is null)
        {
            return NotFound();
        }

        return Ok(speciality);
    }

    [HttpPost]
    public async Task<ActionResult<Speciality>> AddSpeciality([FromBody] Speciality speciality, CancellationToken cancellationToken)
    {
        if (await unitOfWork.Specialities.NameExistsAsync(speciality.Title, excludeId: null, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "This speciality already exists in the database"));
        }

        speciality.Title = speciality.Title.Trim();
        await unitOfWork.Specialities.AddAsync(speciality, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetSpeciality), new { id = speciality.Id }, speciality);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSpeciality(int id, [FromBody] Speciality speciality, CancellationToken cancellationToken)
    {
        if (id != speciality.Id)
        {
            return BadRequest();
        }

        if (await unitOfWork.Specialities.NameExistsAsync(speciality.Title, excludeId: id, cancellationToken))
        {
            return BadRequest("This speciality already exists.");
        }

        speciality.Title = speciality.Title.Trim();
        unitOfWork.Specialities.Update(speciality);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSpeciality(int id, CancellationToken cancellationToken)
    {
        if (await unitOfWork.Specialities.IsInUseAsync(id, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "Cannot delete speciality assigned to doctors"));
        }

        var speciality = await unitOfWork.Specialities.GetByIdAsync(id, cancellationToken);
        if (speciality is null)
        {
            return NotFound();
        }

        unitOfWork.Specialities.Remove(speciality);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

