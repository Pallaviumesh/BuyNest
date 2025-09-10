using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public ReviewsController(BuyNestDbContext db) => _db = db;

    // GET: api/Reviews
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewReadDto>>> Get()
    {
        var reviews = await _db.Reviews
            .Include(r => r.Product)
            .Include(r => r.Customer)
            .Select(r => new ReviewReadDto
            {
                ReviewId = r.ReviewId,
                ProductName = r.Product.Name,
                CustomerName = r.Customer.Name,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedDate = r.CreatedDate
            })
            .ToListAsync();

        return Ok(reviews);
    }

    // GET: api/Reviews/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReviewReadDto>> Get(int id)
    {
        var review = await _db.Reviews
            .Include(r => r.Product)
            .Include(r => r.Customer)
            .Where(r => r.ReviewId == id)
            .Select(r => new ReviewReadDto
            {
                ReviewId = r.ReviewId,
                ProductName = r.Product.Name,
                CustomerName = r.Customer.Name,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedDate = r.CreatedDate
            })
            .FirstOrDefaultAsync();

        return review is null ? NotFound() : Ok(review);
    }

    // POST: api/Reviews
    [HttpPost]
    public async Task<ActionResult<ReviewReadDto>> Post(ReviewCreateDto dto)
    {
        // Validate related entities
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product is null) return BadRequest($"Product with ID {dto.ProductId} not found.");

        var customer = await _db.Users.FindAsync(dto.CustomerId);
        if (customer is null) return BadRequest($"Customer with ID {dto.CustomerId} not found.");

        var review = new Review
        {
            ProductId = dto.ProductId,
            CustomerId = dto.CustomerId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "API"
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        var readDto = new ReviewReadDto
        {
            ReviewId = review.ReviewId,
            ProductName = product.Name,
            CustomerName = customer.Name,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedDate = review.CreatedDate
        };

        return CreatedAtAction(nameof(Get), new { id = review.ReviewId }, readDto);
    }

    // PUT: api/Reviews/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, ReviewCreateDto dto)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review is null) return NotFound();

        // Validate related entities
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product is null) return BadRequest($"Product with ID {dto.ProductId} not found.");

        var customer = await _db.Users.FindAsync(dto.CustomerId);
        if (customer is null) return BadRequest($"Customer with ID {dto.CustomerId} not found.");

        review.ProductId = dto.ProductId;
        review.CustomerId = dto.CustomerId;
        review.Rating = dto.Rating;
        review.Comment = dto.Comment;
        review.UpdatedDate = DateTime.UtcNow;
        review.UpdatedBy = "API";

        _db.Entry(review).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Reviews/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review is null) return NotFound();

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
