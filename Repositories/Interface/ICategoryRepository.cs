using BusinessObjects.Models;

namespace Repositories.Interface
{
    public interface ICategoryRepository
    {
        Task<List<CosmeticCategory>> GetAllAsync();
    }
}