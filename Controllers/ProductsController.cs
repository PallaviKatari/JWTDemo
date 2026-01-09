using JWTDemo.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JWTDemo.Controllers
{
    // Authenticated users can access these endpoints
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;


        public ProductsController(AppDbContext db) => _db = db;


        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Products.ToListAsync());


        [HttpPost]
        public async Task<IActionResult> Create(Product p)
        {
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
            return Ok(p);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product p)
        {
            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound();


            existing.Name = p.Name;
            existing.Price = p.Price;


            await _db.SaveChangesAsync();
            return Ok(existing);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound();


            _db.Products.Remove(existing);
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
