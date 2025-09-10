using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TypeCddmtsController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public TypeCddmtsController(BuyNestDbContext db) => _db = db;

    // GET: api/TypeCddmts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TypeCddmtReadDto>>> Get()
    {
        var list = await _db.TypeCddmts
            .Include(t => t.ClassType)
            .Select(t => new TypeCddmtReadDto
            {
                TypeCddmtId = t.TypeCddmtId,
                Code = t.Code,
                Description = t.Description,
                ClassTypeName = t.ClassType.Name
            })
            .ToListAsync();

        return Ok(list);
    }

    // GET: api/TypeCddmts/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TypeCddmtReadDto>> Get(int id)
    {
        var entity = await _db.TypeCddmts
            .Include(t => t.ClassType)
            .Where(t => t.TypeCddmtId == id)
            .Select(t => new TypeCddmtReadDto
            {
                TypeCddmtId = t.TypeCddmtId,
                Code = t.Code,
                Description = t.Description,
                ClassTypeName = t.ClassType.Name
            })
            .FirstOrDefaultAsync();

        return entity is null ? NotFound() : Ok(entity);
    }

    // POST: api/TypeCddmts
    [HttpPost]
    public async Task<ActionResult<TypeCddmtReadDto>> Post(TypeCddmtCreateDto dto)
    {
        var classType = await _db.ClassTypes.FindAsync(dto.ClassTypeId);
        if (classType is null)
            return BadRequest($"ClassType with ID {dto.ClassTypeId} not found.");

        var type = new TypeCddmt
        {
            ClassTypeId = dto.ClassTypeId,
            Code = dto.Code,
            Description = dto.Description,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "API"
        };

        _db.TypeCddmts.Add(type);
        await _db.SaveChangesAsync();

        var readDto = new TypeCddmtReadDto
        {
            TypeCddmtId = type.TypeCddmtId,
            Code = type.Code,
            Description = type.Description,
            ClassTypeName = classType.Name
        };

        return CreatedAtAction(nameof(Get), new { id = type.TypeCddmtId }, readDto);
    }

    // PUT: api/TypeCddmts/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, TypeCddmtCreateDto dto)
    {
        var type = await _db.TypeCddmts.FindAsync(id);
        if (type is null) return NotFound();

        var classType = await _db.ClassTypes.FindAsync(dto.ClassTypeId);
        if (classType is null)
            return BadRequest($"ClassType with ID {dto.ClassTypeId} not found.");

        type.ClassTypeId = dto.ClassTypeId;
        type.Code = dto.Code;
        type.Description = dto.Description;
        type.UpdatedDate = DateTime.UtcNow;
        type.UpdatedBy = "API";

        _db.Entry(type).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/TypeCddmts/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var type = await _db.TypeCddmts.FindAsync(id);
        if (type is null) return NotFound();

        _db.TypeCddmts.Remove(type);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
