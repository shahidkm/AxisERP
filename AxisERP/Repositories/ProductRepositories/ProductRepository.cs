using AxisERP.Data;
using AxisERP.DTOs.ProductDtos;
using AxisERP.Models;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Repositories.ProductRepositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(   AppDbContext appDbContext)
        {
            _context = appDbContext;    
        }

        public async Task<string> CreateProduct(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return ("Product created Successfully");
        }

        public async Task<List<Product>> GetProducts()
        {
            var products=await _context.Products.ToListAsync();
            return products;
        }
        public async Task<Product> GetProductById(int productId)
        {
            Product product = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == productId);
            return product;
        }
        public async Task<bool> CheckProduct(int id)
        {
            bool product=await _context.Products.AnyAsync(p=>p.ProductId == id);
            return product;
        }

    }
}
