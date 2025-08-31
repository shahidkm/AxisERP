using AxisERP.DTOs.CategoryDtos;
using AxisERP.Models;

namespace AxisERP.Repositories.CategoryRepositories
{
    public interface ICategoryRepository
    {
        Task<string> CreateCategory(Category category);
        Task<List<Category>> GetCategories();
    }
}
