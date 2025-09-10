using BuyNest.API.Data;
using BuyNest.API.DTOs;
using BuyNest.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BuyNest.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly BuyNestDbContext _db;
    public ProductsController(BuyNestDbContext db) => _db = db;

    // GET: api/Products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDto>>> Get()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Select(p => new ProductReadDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryName = p.Category.Name,
                SellerName = p.Seller.Name,
                ImageUrl = p.ImageUrl,
                CreatedDate = p.CreatedDate
            })
            .ToListAsync();

        return Ok(products);
    }

    // GET: api/Products/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductReadDto>> Get(int id)
    {
        var product = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Where(p => p.ProductId == id)
            .Select(p => new ProductReadDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryName = p.Category.Name,
                SellerName = p.Seller.Name,
                ImageUrl = p.ImageUrl,
                CreatedDate = p.CreatedDate
            })
            .FirstOrDefaultAsync();

        return product is null ? NotFound() : Ok(product);
    }

    // POST: api/Products
    [HttpPost]
    public async Task<ActionResult<ProductReadDto>> Post(ProductCreateDto dto)
    {
        // Validate related entities
        var category = await _db.Categories.FindAsync(dto.CategoryId);
        if (category is null) return BadRequest($"Category with ID {dto.CategoryId} not found.");

        var seller = await _db.Users.FindAsync(dto.SellerId);
        if (seller is null) return BadRequest($"Seller with ID {dto.SellerId} not found.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            SellerId = dto.SellerId,
            ImageUrl = dto.ImageUrl,
            CreatedDate = DateTime.UtcNow,
            CreatedBy = "API"
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        var readDto = new ProductReadDto
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CategoryName = category.Name,
            SellerName = seller.Name,
            ImageUrl = product.ImageUrl,
            CreatedDate = product.CreatedDate
        };

        return CreatedAtAction(nameof(Get), new { id = product.ProductId }, readDto);
    }

    // PUT: api/Products/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, ProductCreateDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        // Validate related entities
        var category = await _db.Categories.FindAsync(dto.CategoryId);
        if (category is null) return BadRequest($"Category with ID {dto.CategoryId} not found.");

        var seller = await _db.Users.FindAsync(dto.SellerId);
        if (seller is null) return BadRequest($"Seller with ID {dto.SellerId} not found.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.CategoryId = dto.CategoryId;
        product.SellerId = dto.SellerId;
        product.ImageUrl = dto.ImageUrl;
        product.UpdatedDate = DateTime.UtcNow;
        product.UpdatedBy = "API";

        _db.Entry(product).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Products/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
