using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassTypesController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public ClassTypesController(BuyNestDbContext db) => _db = db;

    // GET: api/ClassTypes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassTypeReadDto>>> Get()
    {
        var classTypes = await _db.ClassTypes
            .Include(c => c.TypeCodes)
            .Select(c => new ClassTypeReadDto
            {
                ClassTypeId = c.ClassTypeId,
                Name = c.Name,
                Description = c.Description,
                TypeCodes = c.TypeCodes.Select(tc => new TypeCddmtReadDto
                {
                    TypeCddmtId = tc.TypeCddmtId,
                    Description = tc.Description
                }).ToList()
            })
            .ToListAsync();

        return Ok(classTypes);
    }

    // GET: api/ClassTypes/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassTypeReadDto>> Get(int id)
    {
        var classType = await _db.ClassTypes
            .Include(c => c.TypeCodes)
            .Where(c => c.ClassTypeId == id)
            .Select(c => new ClassTypeReadDto
            {
                ClassTypeId = c.ClassTypeId,
                Name = c.Name,
                Description = c.Description,
                TypeCodes = c.TypeCodes.Select(tc => new TypeCddmtReadDto
                {
                    TypeCddmtId = tc.TypeCddmtId,
                    Description = tc.Description
                }).ToList()
            })
            .FirstOrDefaultAsync();

        return classType is null ? NotFound() : Ok(classType);
    }

    // POST: api/ClassTypes
    [HttpPost]
    public async Task<ActionResult<ClassTypeReadDto>> Post(ClassTypeCreateDto dto)
    {
        var classType = new ClassType
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _db.ClassTypes.Add(classType);
        await _db.SaveChangesAsync();

        var readDto = new ClassTypeReadDto
        {
            ClassTypeId = classType.ClassTypeId,
            Name = classType.Name,
            Description = classType.Description,
            TypeCodes = new List<TypeCddmtReadDto>()
        };

        return CreatedAtAction(nameof(Get), new { id = classType.ClassTypeId }, readDto);
    }

    // PUT: api/ClassTypes/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, ClassTypeCreateDto dto)
    {
        var classType = await _db.ClassTypes.FindAsync(id);
        if (classType is null) return NotFound();

        classType.Name = dto.Name;
        classType.Description = dto.Description;
        classType.UpdatedDate = DateTime.UtcNow;
        classType.UpdatedBy = "System";

        _db.Entry(classType).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/ClassTypes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var classType = await _db.ClassTypes.FindAsync(id);
        if (classType is null) return NotFound();

        _db.ClassTypes.Remove(classType);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
