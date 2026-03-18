using ClinicBooking.Api.Helper;
using ClinicBooking.Application.Interfaces.Persistence;
using ClinicBooking.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class CategoriesController(IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await unitOfWork.Categories.ListAsync(cancellationToken);
        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> GetCategory(int id, CancellationToken cancellationToken)
    {
        var category = await unitOfWork.Categories.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound($"Category with ID {id} not found.");
        }

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> AddCategory([FromBody] Category category, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (await unitOfWork.Categories.NameExistsAsync(category.CategoryName, excludeId: null, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "This category already exists in the database."));
        }

        category.CategoryName = category.CategoryName.Trim();
        await unitOfWork.Categories.AddAsync(category, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category category, CancellationToken cancellationToken)
    {
        if (id != category.Id)
        {
            return BadRequest(new ResponseApi(400, "Mismatched category Id."));
        }

        if (await unitOfWork.Categories.NameExistsAsync(category.CategoryName, excludeId: id, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "This category already exists."));
        }

        category.CategoryName = category.CategoryName.Trim();
        unitOfWork.Categories.Update(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken cancellationToken)
    {
        if (await unitOfWork.Categories.IsInUseAsync(id, cancellationToken))
        {
            return BadRequest(new ResponseApi(400, "Cannot delete a category with scheduled appointments."));
        }

        var category = await unitOfWork.Categories.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound($"Category with ID {id} not found");
        }

        unitOfWork.Categories.Remove(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

