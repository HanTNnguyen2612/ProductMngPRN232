using BusinessObjects.Models;
using Repositories.Interface;
using Services.Interface;

namespace Services.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Task<CosmeticInformation> CreateAsync(CosmeticInformation cosmeticInformation)
        {
            return _productRepository.CreateAsync(cosmeticInformation);
        }

        public Task<CosmeticInformation?> DeleteAsync(string id)
        {
            return _productRepository.DeleteAsync(id);
        }

        public Task<List<CosmeticInformation>> GetAllAsync()
        {
            return _productRepository.GetAllAsync();
        }

        public Task<CosmeticInformation?> GetByIdAsync(string id)
        {
            return _productRepository.GetByIdAsync(id);
        }

        public Task<CosmeticInformation?> UpdateAsync(CosmeticInformation cosmeticInformation, string id)
        {
            return _productRepository.UpdateAsync(cosmeticInformation, id);
        }
    }
}