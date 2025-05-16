using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.FoodMenu.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FoodApp.FoodMenu.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService service) : ControllerBase
{
    //=====================================================================================================
    [EnableRateLimiting("FoodMenu-creation-limiter")]
    [Authorize(Policy = "WritePolicy")]
    [HttpPost]
    public async Task<ActionResult<CategoryResponseContract>> Create([FromBody] CategoryRequestContract contract)
    {
        try
        {
            CategoryResponseContract? created = await service.CreateAsync(contract);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
    //=====================================================================================================
    [HttpGet]
    public async Task<ActionResult<List<CategoryResponseContract>>> GetAll()
    {
        try
        {
            List<CategoryResponseContract> result = await service.GetAllAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
    //=====================================================================================================
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryResponseContract>> GetById(int id)
    {
        try
        {
            CategoryResponseContract category = await service.GetByIdAsync(id);
            return Ok(category);
        }
        catch (ApplicationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
    //=====================================================================================================
    [Authorize(Policy = "WritePolicy")]
    [HttpPut("{id}")]
    public async Task<ActionResult<CategoryResponseContract>> Update(int id, [FromBody] CategoryRequestContract contract)
    {
        try
        {
            CategoryResponseContract updated = await service.UpdateAsync(id, contract);
            return Ok(updated);
        }
        catch (ApplicationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
    //=====================================================================================================
    [HttpDelete("{id}")]
    [Authorize(Policy = "WritePolicy")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await service.DeleteAsync(id);
            return NoContent();
        }
        catch (ApplicationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
    //=====================================================================================================
}
