using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly BuyNestDbContext _db;

    public CategoriesController(BuyNestDbContext db)
    {
        _db = db;
    }

    // GET: api/Categories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryReadDto>>> Get()
    {
        var categories = await _db.Categories
            .Select(c => new CategoryReadDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description,
                CreatedDate = c.CreatedDate
            })
            .ToListAsync();

        return Ok(categories);
    }

    // GET: api/Categories/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryReadDto>> Get(int id)
    {
        var category = await _db.Categories
            .Where(c => c.CategoryId == id)
            .Select(c => new CategoryReadDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description,
                CreatedDate = c.CreatedDate
            })
            .FirstOrDefaultAsync();

        if (category == null) return NotFound();
        return Ok(category);
    }

    // POST: api/Categories
    [HttpPost]
    public async Task<ActionResult<CategoryReadDto>> Post(CategoryCreateDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        var readDto = new CategoryReadDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description,
            CreatedDate = category.CreatedDate
        };

        return CreatedAtAction(nameof(Get), new { id = category.CategoryId }, readDto);
    }

    // PUT: api/Categories/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, CategoryCreateDto dto)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.UpdatedDate = DateTime.UtcNow;
        category.UpdatedBy = "System";

        _db.Entry(category).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Categories/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category == null) return NotFound();

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
