using BusinessObjects.Models;
using Repositories.Interface;
using Services.Interface;

namespace Services.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;

        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public Task<SystemAccount?> GetByIdAsync(int id)
        {
            return _accountRepository.GetByIdAsync(id);
        }
    }
}