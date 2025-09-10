using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartsController : ControllerBase
{
    private readonly BuyNestDbContext _db;

    public CartsController(BuyNestDbContext db)
    {
        _db = db;
    }

    // GET: api/Carts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CartReadDto>>> Get()
    {
        var carts = await _db.Carts
            .Include(c => c.Customer)
            .Include(c => c.Product)
            .Select(c => new CartReadDto
            {
                CartId = c.CartId,
                CustomerId = c.CustomerId,
                CustomerName = c.Customer.Name,
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                Quantity = c.Quantity,
                CreatedDate = c.CreatedDate,
                UpdatedDate = c.UpdatedDate
            })
            .ToListAsync();

        return Ok(carts);
    }

    // GET: api/Carts/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CartReadDto>> Get(int id)
    {
        var cart = await _db.Carts
            .Include(c => c.Customer)
            .Include(c => c.Product)
            .Where(c => c.CartId == id)
            .Select(c => new CartReadDto
            {
                CartId = c.CartId,
                CustomerId = c.CustomerId,
                CustomerName = c.Customer.Name,
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                Quantity = c.Quantity,
                CreatedDate = c.CreatedDate,
                UpdatedDate = c.UpdatedDate
            })
            .FirstOrDefaultAsync();

        if (cart == null)
            return NotFound();

        return Ok(cart);
    }

    // POST: api/Carts
    [HttpPost]
    public async Task<ActionResult<CartReadDto>> Post(CartCreateDto dto)
    {
        // Check if Customer exists
        var customerExists = await _db.Users.AnyAsync(u => u.UserId == dto.CustomerId);
        if (!customerExists)
            return BadRequest($"Customer with ID {dto.CustomerId} does not exist.");

        // Check if Product exists
        var productExists = await _db.Products.AnyAsync(p => p.ProductId == dto.ProductId);
        if (!productExists)
            return BadRequest($"Product with ID {dto.ProductId} does not exist.");

        var cart = new Cart
        {
            CustomerId = dto.CustomerId,
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();

        // Map to CartReadDto
        var readDto = new CartReadDto
        {
            CartId = cart.CartId,
            CustomerId = cart.CustomerId,
            CustomerName = (await _db.Users.FindAsync(cart.CustomerId))?.Name ?? "",
            ProductId = cart.ProductId,
            ProductName = (await _db.Products.FindAsync(cart.ProductId))?.Name ?? "",
            Quantity = cart.Quantity,
            CreatedDate = cart.CreatedDate,
            UpdatedDate = cart.UpdatedDate
        };

        return CreatedAtAction(nameof(Get), new { id = cart.CartId }, readDto);
    }

    // PUT: api/Carts/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, CartCreateDto dto)
    {
        var cart = await _db.Carts.FindAsync(id);
        if (cart == null)
            return NotFound();

        // Check if new Customer exists
        if (!await _db.Users.AnyAsync(u => u.UserId == dto.CustomerId))
            return BadRequest($"Customer with ID {dto.CustomerId} does not exist.");

        // Check if new Product exists
        if (!await _db.Products.AnyAsync(p => p.ProductId == dto.ProductId))
            return BadRequest($"Product with ID {dto.ProductId} does not exist.");

        cart.CustomerId = dto.CustomerId;
        cart.ProductId = dto.ProductId;
        cart.Quantity = dto.Quantity;
        cart.UpdatedDate = DateTime.UtcNow;
        cart.UpdatedBy = "System";

        _db.Entry(cart).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Carts/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cart = await _db.Carts.FindAsync(id);
        if (cart == null)
            return NotFound();

        _db.Carts.Remove(cart);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
