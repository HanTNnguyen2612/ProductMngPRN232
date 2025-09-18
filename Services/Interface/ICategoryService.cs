using BusinessObjects.Models;

namespace Services.Interface
{
    public interface ICategoryService
    {
        Task<List<CosmeticCategory>> GetAllAsync();
    }
}