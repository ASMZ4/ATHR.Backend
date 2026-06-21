using ATHR.Domain.Entities;
using ATHR.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATHR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Perfume>>> GetAllProducts()
        {
            return await _context.Perfumes.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Perfume>> GetProductById(int id)
        {
            var perfume = await _context.Perfumes.FindAsync(id);

            if (perfume == null)
            {
                return NotFound($"Perfume with ID {id} not found.");
            }

            return Ok(perfume);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Perfume>> CreateProduct([FromBody] Perfume perfume)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Perfumes.Add(perfume);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductById), new { id = perfume.Id }, perfume);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Perfume updatedPerfume)
        {
            if (id != updatedPerfume.Id)
            {
                return BadRequest("Product ID mismatch.");
            }

            var existingPerfume = await _context.Perfumes.FindAsync(id);

            if (existingPerfume == null)
            {
                return NotFound($"Perfume with ID {id} not found.");
            }

            existingPerfume.Name = updatedPerfume.Name;
            existingPerfume.Brand = updatedPerfume.Brand;
            existingPerfume.Price = updatedPerfume.Price;
            existingPerfume.Description = updatedPerfume.Description;
            existingPerfume.ImageUrl = updatedPerfume.ImageUrl;
            existingPerfume.StockQuantity = updatedPerfume.StockQuantity;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "An error occurred while updating the product in the database.");
            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var perfume = await _context.Perfumes.FindAsync(id);

            if (perfume == null)
            {
                return NotFound($"Perfume with ID {id} not found.");
            }

            _context.Perfumes.Remove(perfume);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Perfume deleted successfully from inventory." });
        }
    }
}