using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderItemsController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public OrderItemsController(BuyNestDbContext db) => _db = db;

    // GET: api/OrderItems
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderItemReadDto>>> Get()
    {
        var items = await _db.OrderItems
            .Include(oi => oi.Product)
            .Select(oi => new OrderItemReadDto
            {
                OrderItemId = oi.OrderItemId,
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                Price = oi.Price
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/OrderItems/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderItemReadDto>> Get(int id)
    {
        var item = await _db.OrderItems
            .Include(oi => oi.Product)
            .Where(oi => oi.OrderItemId == id)
            .Select(oi => new OrderItemReadDto
            {
                OrderItemId = oi.OrderItemId,
                ProductName = oi.Product.Name,
                Quantity = oi.Quantity,
                Price = oi.Price
            })
            .FirstOrDefaultAsync();

        return item is null ? NotFound() : Ok(item);
    }

    // POST: api/OrderItems
    [HttpPost]
    public async Task<ActionResult<OrderItemReadDto>> Post(OrderItemCreateDto dto)
    {
        // Validate Product exists
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product is null) return BadRequest("Invalid ProductId.");

        var item = new OrderItem
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            Price = dto.Price,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _db.OrderItems.Add(item);
        await _db.SaveChangesAsync();

        var readDto = new OrderItemReadDto
        {
            OrderItemId = item.OrderItemId,
            ProductName = product.Name,
            Quantity = item.Quantity,
            Price = item.Price
        };

        return CreatedAtAction(nameof(Get), new { id = item.OrderItemId }, readDto);
    }

    // PUT: api/OrderItems/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, OrderItemCreateDto dto)
    {
        var item = await _db.OrderItems.FindAsync(id);
        if (item is null) return NotFound();

        // Validate Product exists
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product is null) return BadRequest("Invalid ProductId.");

        item.ProductId = dto.ProductId;
        item.Quantity = dto.Quantity;
        item.Price = dto.Price;
        item.UpdatedDate = DateTime.UtcNow;
        item.UpdatedBy = "System";

        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/OrderItems/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.OrderItems.FindAsync(id);
        if (item is null) return NotFound();

        _db.OrderItems.Remove(item);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
