using BusinessObjects.Models;

namespace Services.Interface
{
    public interface IAccountService
    {
        Task<SystemAccount?> GetByIdAsync(int id);
    }
}