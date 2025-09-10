using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public OrdersController(BuyNestDbContext db) => _db = db;

    // GET: api/Orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderReadDto>>> Get()
    {
        var orders = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderStatus)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Select(o => new OrderReadDto
            {
                OrderId = o.OrderId,
                CustomerName = o.Customer.Name,
                OrderStatus = o.OrderStatus.Description,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Items = o.Items.Select(i => new OrderItemReadDto
                {
                    OrderItemId = i.OrderItemId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            })
            .ToListAsync();

        return Ok(orders);
    }

    // GET: api/Orders/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderReadDto>> Get(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderStatus)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.OrderId == id)
            .Select(o => new OrderReadDto
            {
                OrderId = o.OrderId,
                CustomerName = o.Customer.Name,
                OrderStatus = o.OrderStatus.Description,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Items = o.Items.Select(i => new OrderItemReadDto
                {
                    OrderItemId = i.OrderItemId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            })
            .FirstOrDefaultAsync();

        return order is null ? NotFound() : Ok(order);
    }

    // POST: api/Orders
    [HttpPost]
    public async Task<ActionResult<OrderReadDto>> Post(OrderCreateDto dto)
    {
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            OrderStatusId = dto.OrderStatusId,
            TotalAmount = dto.TotalAmount,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "System"
        };

        foreach (var itemDto in dto.Items)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                Price = itemDto.Price,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "System"
            });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        var readDto = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderStatus)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Where(o => o.OrderId == order.OrderId)
            .Select(o => new OrderReadDto
            {
                OrderId = o.OrderId,
                CustomerName = o.Customer.Name,
                OrderStatus = o.OrderStatus.Description,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Items = o.Items.Select(i => new OrderItemReadDto
                {
                    OrderItemId = i.OrderItemId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            })
            .FirstAsync();

        return CreatedAtAction(nameof(Get), new { id = order.OrderId }, readDto);
    }

    // PUT: api/Orders/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, OrderCreateDto dto)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order is null) return NotFound();

        order.CustomerId = dto.CustomerId;
        order.OrderStatusId = dto.OrderStatusId;
        order.TotalAmount = dto.TotalAmount;
        order.UpdatedDate = DateTime.UtcNow;
        order.UpdatedBy = "System";

        _db.OrderItems.RemoveRange(order.Items);
        order.Items.Clear();

        foreach (var itemDto in dto.Items)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                Price = itemDto.Price,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "System"
            });
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Orders/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order is null) return NotFound();

        _db.OrderItems.RemoveRange(order.Items);
        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
