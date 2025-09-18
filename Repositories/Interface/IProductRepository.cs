using BusinessObjects.Models;

namespace Repositories.Interface
{
    public interface IProductRepository
    {
        Task<List<CosmeticInformation>> GetAllAsync();

        Task<CosmeticInformation?> GetByIdAsync(string id);

        Task<CosmeticInformation> CreateAsync(CosmeticInformation cosmeticInformation);

        Task<CosmeticInformation?> UpdateAsync(CosmeticInformation cosmeticInformation, string id);

        Task<CosmeticInformation?> DeleteAsync(string id);
    }
}