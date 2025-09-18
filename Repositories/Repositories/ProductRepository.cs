using BusinessObjects.Models;
using DataAccessObjects.DAO;
using Repositories.Interface;

namespace Repositories.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public Task<CosmeticInformation> CreateAsync(CosmeticInformation cosmeticInformation)
        {
            return ProductDAO.Instance.CreateAsync(cosmeticInformation);
        }

        public Task<CosmeticInformation?> DeleteAsync(string id)
        {
            return ProductDAO.Instance.DeleteAsync(id);
        }

        public Task<List<CosmeticInformation>> GetAllAsync()
        {
            return ProductDAO.Instance.GetAllAsync();
        }

        public Task<CosmeticInformation?> GetByIdAsync(string id)
        {
            return ProductDAO.Instance.GetByIdAsync(id);
        }

        public Task<CosmeticInformation?> UpdateAsync(CosmeticInformation cosmeticInformation, string id)
        {
            return ProductDAO.Instance.UpdateAsync(cosmeticInformation, id);
        }
    }
}