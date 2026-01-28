using citas1.Data;
using citas1.Interfaces;
using Citas1.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace citas1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        //private readonly AppDbContext _db;

        private readonly IProductService _service;

        //public ProductController(AppDbContext db)
        //{
        //    _db = db;
        //}
        public ProductController(IProductService service)
        {
            _service = service;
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
            //var products = await _db.Products.ToListAsync();
            return Ok(await _service.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Post(Product product)
        {
            var result = await _service.CreateAsync(product);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }
    }
}
