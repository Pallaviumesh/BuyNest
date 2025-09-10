using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public UsersController(BuyNestDbContext db) => _db = db;

    // GET: api/Users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserReadDto>>> Get()
    {
        var users = await _db.Users.Include(u => u.Role).ToListAsync();

        var result = users.Select(u => new UserReadDto
        {
            UserId = u.UserId,
            Name = u.Name,
            Email = u.Email,
            RoleName = u.Role.Name,
            CreatedDate = u.CreatedDate,
            CreatedBy = u.CreatedBy ?? "",
            UpdatedDate = u.UpdatedDate,
            UpdatedBy = u.UpdatedBy
        }).ToList();

        return Ok(result);
    }

    // GET: api/Users/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserReadDto>> Get(int id)
    {
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
        if (user == null) return NotFound();

        var dto = new UserReadDto
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            RoleName = user.Role.Name,
            CreatedDate = user.CreatedDate,
            CreatedBy = user.CreatedBy ?? "",
            UpdatedDate = user.UpdatedDate,
            UpdatedBy = user.UpdatedBy
        };

        return Ok(dto);
    }

    // POST: api/Users
    [HttpPost]
    public async Task<ActionResult<UserReadDto>> Post(UserCreateDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = dto.PasswordHash,
            RoleId = dto.RoleId,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "API"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var result = new UserReadDto
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            RoleName = (await _db.RoleTypes.FindAsync(user.RoleId))?.Name ?? "",
            CreatedDate = user.CreatedDate,
            CreatedBy = user.CreatedBy
        };

        return CreatedAtAction(nameof(Get), new { id = user.UserId }, result);
    }

    // PUT: api/Users/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, UserCreateDto dto)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.PasswordHash = dto.PasswordHash;
        user.RoleId = dto.RoleId;
        user.UpdatedDate = DateTime.UtcNow;
        user.UpdatedBy = "API";

        _db.Entry(user).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Users/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
