using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects.DAO
{
    public class AccountDAO : SingletonBase<AccountDAO>
    {
        private readonly CosmeticsDbContext _context;

        public AccountDAO()
        {
            _context = new CosmeticsDbContext();
        }

        public async Task<SystemAccount?> GetByIdAsync(int id)
        {
            var account = await _context.SystemAccounts.FirstOrDefaultAsync(s => s.AccountId.Equals(id));
            return account;
        }
    }
}