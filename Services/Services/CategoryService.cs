using BusinessObjects.Models;
using Repositories.Interface;
using Services.Interface;

namespace Services.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public Task<List<CosmeticCategory>> GetAllAsync()
        {
            return _categoryRepository.GetAllAsync();
        }
    }
}