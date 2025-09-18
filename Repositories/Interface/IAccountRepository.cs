using BusinessObjects.Models;

namespace Repositories.Interface
{
    public interface IAccountRepository
    {
        Task<SystemAccount?> GetByIdAsync(int id);
    }
}