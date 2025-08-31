using AxisERP.DTOs.CategoryDtos;
using AxisERP.Models;
using AxisERP.Repositories.CategoryRepositories;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Services.CategoryServices
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _repository = categoryRepository;
            
        }
        public async Task<string> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            Category category = new Category
            {
                Name = createCategoryDto.Name,
                Description = createCategoryDto.Description,
                EntryBy = createCategoryDto.EntryBy,
            };
            string response=await _repository.CreateCategory(category);
            return response;
        }

        public async Task<List<Category>> GetCategories()
        {
            var categories = await _repository.GetCategories();
            return categories;
        }
    }
}
