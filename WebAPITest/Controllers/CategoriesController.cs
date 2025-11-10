using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPITest.Models;

namespace WebAPITest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly StoreDbContext _context;

        public CategoriesController(StoreDbContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            var result = await _context.Categories.AsNoTracking().ToListAsync();
            return result;
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return category;
        }

        // PUT: api/Categories/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(Guid id, Category category)
        {
            if (id != category.Id)
            {
                return BadRequest();
            }

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Categories
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCategory", new { id = category.Id }, category);
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            category.IsActive = false;
            ///_context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            ///return NoContent();
            return Ok(category);
        }

        [HttpGet("{id}/summary")]
        public async Task<IActionResult> GetCategorySummary(Guid id)
        {
            var summary = await _context.Categories
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    CategoryId = c.Id,
                    c.Name,
                    c.Description,
                    TotalProducts = c.Products.Count(),
                    TotalActiveProducts = c.Products.Count(p => p.IsActive),
                    AveragePrice = c.Products.Any() ? c.Products.Average(p => p.Price) : 0,
                    TotalInventoryValue = c.Products.Sum(p => p.Price * p.StockQuantity),
                    MinPrice = c.Products.Any() ? c.Products.Min(p => p.Price) : 0,
                    MaxPrice = c.Products.Any() ? c.Products.Max(p => p.Price) : 0,
                    OutOfStockCount = c.Products.Count(p => p.StockQuantity == 0)
                })
                .FirstOrDefaultAsync();

            if (summary == null)
                return NotFound();

            return Ok(summary);
        }

        private bool CategoryExists(Guid id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}
