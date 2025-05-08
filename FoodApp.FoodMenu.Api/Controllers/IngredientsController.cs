using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.FoodMenu.Api.Contracts.Ingredients;
using FoodApp.FoodMenu.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FoodApp.FoodMenu.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/ingredients")]
public class IngredientsController(IIngredientService service) : ControllerBase
{
    //=====================================================================================================
    [EnableRateLimiting("FoodMenu-creation-limiter")]
    [Authorize(Policy = "WritePolicy")]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] IngredientRequestContract contract)
    {
        try
        {
            var created = await service.AddAsync(contract);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    //=====================================================================================================
    [HttpGet]
    [Authorize(Policy = "ReadPolicy")]
    public async Task<ActionResult<List<IngredientResponseContract>>> GetAll()
    {
        var result = await service.GetAllAsync();
        return Ok(result);
    }
    //=====================================================================================================
    [HttpGet("{id}")]
    [Authorize(Policy = "ReadPolicy")]
    public async Task<ActionResult<IngredientResponseContract>> GetById(int id)
    {
        var ingredient = await service.GetByIdAsync(id);
        if (ingredient is null)
            return NotFound();

        return Ok(ingredient);
    }
    //=====================================================================================================
    [EnableRateLimiting("FoodMenu-creation-limiter")]
    [Authorize(Policy = "WritePolicy")]
    [HttpPut("{id}")]
    public async Task<ActionResult<IngredientResponseContract>> Update(int id, [FromBody] IngredientRequestContract contract)
    {
        try
        {
            var updated = await service.UpdateAsync(id, contract);
            return Ok(updated);
        }
        catch (ApplicationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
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
            return StatusCode(500, ex.Message);
        }
    }
    //=====================================================================================================
}
