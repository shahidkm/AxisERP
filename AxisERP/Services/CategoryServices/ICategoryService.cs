using AxisERP.DTOs.CategoryDtos;
using AxisERP.Models;

namespace AxisERP.Services.CategoryServices
{
    public interface ICategoryService
    {
        Task<string> CreateCategory(CreateCategoryDto createCategoryDto);
        Task<List<Category>> GetCategories();
    }
}
