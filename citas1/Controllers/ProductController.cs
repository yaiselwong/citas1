using citas1.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace citas1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductController(AppDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new[]
            {
            new { Id = 1, Name = "Balazs Boxing Gloves" },
            new { Id = 2, Name = "Punch Shield" }
        });
        }

        [HttpGet("all")]
        public async Task<IActionResult> Getall()
        {
            var products = await _db.Products.ToListAsync();
            return Ok(products);
        }
    }
}
