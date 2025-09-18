using BusinessObjects.Models;
using DataAccessObjects.DAO;
using Repositories.Interface;

namespace Repositories.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        public Task<List<CosmeticCategory>> GetAllAsync()
        {
            return CategoryDAO.Instance.GetAllAsync();
        }
    }
}