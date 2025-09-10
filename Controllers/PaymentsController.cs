using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public PaymentsController(BuyNestDbContext db) => _db = db;

    // GET: api/Payments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentReadDto>>> Get()
    {
        var payments = await _db.Payments
            .Include(p => p.Order)
                .ThenInclude(o => o.Customer)
            .Select(p => new PaymentReadDto
            {
                PaymentId = p.PaymentId,
                CustomerName = p.Order.Customer.Name,
                PaymentType = p.PaymentTypeId.ToString(), // integer as string
                Amount = p.Amount,
                PaymentDate = p.CreatedDate,
                Status = p.Status
            })
            .ToListAsync();

        return Ok(payments);
    }

    // GET: api/Payments/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentReadDto>> Get(int id)
    {
        var payment = await _db.Payments
            .Include(p => p.Order)
                .ThenInclude(o => o.Customer)
            .Where(p => p.PaymentId == id)
            .Select(p => new PaymentReadDto
            {
                PaymentId = p.PaymentId,
                CustomerName = p.Order.Customer.Name,
                PaymentType = p.PaymentTypeId.ToString(),
                Amount = p.Amount,
                PaymentDate = p.CreatedDate,
                Status = p.Status
            })
            .FirstOrDefaultAsync();

        return payment is null ? NotFound() : Ok(payment);
    }

    // POST: api/Payments
    [HttpPost]
    public async Task<ActionResult<PaymentReadDto>> Post(PaymentCreateDto dto)
    {
        var order = await _db.Orders.FindAsync(dto.OrderId);
        if (order is null)
            return BadRequest($"Order with ID {dto.OrderId} not found.");

        var payment = new Payment
        {
            OrderId = dto.OrderId,
            PaymentTypeId = dto.PaymentTypeId,
            Amount = dto.Amount,
            Status = dto.Status,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "API"
        };

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        var readDto = new PaymentReadDto
        {
            PaymentId = payment.PaymentId,
            CustomerName = order.Customer.Name,
            PaymentType = payment.PaymentTypeId.ToString(),
            Amount = payment.Amount,
            PaymentDate = payment.CreatedDate,
            Status = payment.Status
        };

        return CreatedAtAction(nameof(Get), new { id = payment.PaymentId }, readDto);
    }

    // PUT: api/Payments/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, PaymentCreateDto dto)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null) return NotFound();

        var order = await _db.Orders.FindAsync(dto.OrderId);
        if (order is null) return BadRequest($"Order with ID {dto.OrderId} not found.");

        payment.OrderId = dto.OrderId;
        payment.PaymentTypeId = dto.PaymentTypeId;
        payment.Amount = dto.Amount;
        payment.Status = dto.Status;
        payment.UpdatedDate = DateTime.UtcNow;
        payment.UpdatedBy = "API";

        _db.Entry(payment).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Payments/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var payment = await _db.Payments.FindAsync(id);
        if (payment is null) return NotFound();

        _db.Payments.Remove(payment);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
