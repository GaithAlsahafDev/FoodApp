using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.FoodMenu.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FoodApp.FoodMenu.Api.Controllers
{
    [Route("api/dishes")]
    [Authorize]
    [ApiController]
    public class DishesController(IDishService dishService) : ControllerBase
    {
        //=====================================================================================================
        [EnableRateLimiting("FoodMenu-creation-limiter")]
        [Authorize(Policy = "WritePolicy")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DishResponseContract>> Create(
            [FromForm] DishRequestContract request)
        {
            try
            {
                var dish = await dishService.CreateAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = dish.Id }, dish);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Something went wrong: {ex.Message}, detils: {ex}");
            }
        }
        //=====================================================================================================        
        [EnableRateLimiting("FoodMenu-creation-limiter")]
        [Authorize(Policy = "WritePolicy")]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DishResponseContract>> Update(
            int id,
            [FromForm] DishRequestContract request,
            [FromForm] IFormFile? imageFile)
        {
            try
            {
                var updated = await dishService.UpdateAsync(id, request, imageFile);
                return Ok(updated);
            }
            catch (ApplicationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Something went wrong: {ex.Message}");
            }
        }
        //=====================================================================================================
        [HttpDelete("{id}")]
        [Authorize(Policy = "WritePolicy")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await dishService.DeleteAsync(id);
                return NoContent();
            }
            catch (ApplicationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Something went wrong: {ex.Message}");
            }
        }
        //=====================================================================================================
        [HttpGet]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<List<DishResponseContract>>> GetAll()
        {
            try
            {
                var dishes = await dishService.GetAllAsync();
                return Ok(dishes);
            }
            catch (ApplicationException ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        //=====================================================================================================
        [HttpGet("{id}")]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<DishResponseContract>> GetById(int id)
        {
            try
            {
                var dish = await dishService.GetByIdAsync(id);
                if (dish is null)
                    return NotFound();

                return Ok(dish);
            }
            catch (ApplicationException ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        //=====================================================================================================
    }
}
