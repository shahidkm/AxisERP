using AxisERP.Data;
using AxisERP.Models;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Repositories.ProductWarehouseRepositories
{
    public class ProductWarehouseRepository : IProductWarehouseRepository
    {
        private readonly AppDbContext _context;
        public ProductWarehouseRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task<string> CreateProductWarehouse(ProductWarehouse productWarehouse)
        {
            // 1. Find the product by ID
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == productWarehouse.ProductId);

            if (product == null)
            {
                return "Product not found";
            }

            // 2. Null safety and type-safe addition
            product.Stock = product.Stock + productWarehouse.Quantity;

            // 3. Add the product-warehouse entry
            await _context.ProductWarehouses.AddAsync(productWarehouse);

            // 4. Save all changes in a single transaction
            await _context.SaveChangesAsync();

            return "Product warehouse created successfully";
        }

        public async Task<List<ProductWarehouse>> GetProductWarehouses()
        {
            var productWarehouses=await _context.ProductWarehouses.ToListAsync();
            return productWarehouses;
        }
 
    }
}
