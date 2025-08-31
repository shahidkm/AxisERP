using AxisERP.Data;
using AxisERP.Models;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Repositories.CategoryRepositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<string> CreateCategory(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return ("Category created successfully");
        }

        public async Task<List<Category>> GetCategories()
        {
            var categories =await _context.Categories.ToListAsync();
            return categories;
        }
    }
}
