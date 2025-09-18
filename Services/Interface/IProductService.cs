using BusinessObjects.Models;

namespace Services.Interface
{
    public interface IProductService
    {
        Task<List<CosmeticInformation>> GetAllAsync();

        Task<CosmeticInformation?> GetByIdAsync(string id);

        Task<CosmeticInformation> CreateAsync(CosmeticInformation cosmeticInformation);

        Task<CosmeticInformation?> UpdateAsync(CosmeticInformation cosmeticInformation, string id);

        Task<CosmeticInformation?> DeleteAsync(string id);
    }
}