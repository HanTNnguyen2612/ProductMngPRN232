using BusinessObjects.Models;
using DataAccessObjects.DAO;
using Repositories.Interface;

namespace Repositories.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        public Task<SystemAccount?> GetByIdAsync(int id)
        {
            return AccountDAO.Instance.GetByIdAsync(id);
        }
    }
}