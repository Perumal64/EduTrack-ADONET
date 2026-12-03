
using EduTrack.ADONET.API.DTOs.Categories;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Interfaces.Services;

namespace EduTrack.ADONET.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository
            _categoryRepository;

        public CategoryService(
            ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories =
                await _categoryRepository.GetAllAsync();

            var categoryDtos = categories.Select(
                category => new CategoryDto
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    Description = category.Description
                })
                .ToList();

            return categoryDtos;
        }
    }
}
