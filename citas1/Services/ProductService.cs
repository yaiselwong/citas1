using citas1.Data.UoW;
using citas1.Interfaces;
using Citas1.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace citas1.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;

        public ProductService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _uow.Products.GetAllAsync();
        }

        public async Task<Product> CreateAsync(Product product)
        {
            await _uow.Products.AddAsync(product);
            await _uow.SaveAsync();
            return product;
        }
    }
}
