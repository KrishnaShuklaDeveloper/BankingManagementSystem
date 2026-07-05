using BankingManagementSystem.Models;
using BankingManagementSystem.Repositories;

namespace BankingManagementSystem.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly ITransactionRepository _transactionRepository;

        public AccountService(
            IAccountRepository accountRepository,
            ICustomerRepository customerRepository,
            ITransactionRepository transactionRepository)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _transactionRepository = transactionRepository;
        }

        public Task<IEnumerable<Account>> GetAllAsync() => _accountRepository.GetAllWithCustomerAsync();

        public Task<Account?> GetByIdAsync(int id) => _accountRepository.GetByIdWithCustomerAsync(id);

        public Task<IEnumerable<Account>> GetByCustomerIdAsync(int customerId) => _accountRepository.GetByCustomerIdAsync(customerId);

        public async Task<(bool Success, string? Error, Account? Account)> CreateAccountAsync(int customerId, AccountType type, decimal openingBalance)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null) return (false, "Customer not found.", null);

            if (openingBalance < 0)
                return (false, "Opening balance cannot be negative.", null);

            var account = new Account
            {
                AccountNumber = await GenerateUniqueAccountNumberAsync(),
                CustomerId = customerId,
                AccountType = type,
                Balance = openingBalance,
                Status = AccountStatus.Active
            };

            await _accountRepository.AddAsync(account);
            await _accountRepository.SaveChangesAsync();

            if (openingBalance > 0)
            {
                await _transactionRepository.AddAsync(new Transaction
                {
                    AccountId = account.Id,
                    Type = TransactionType.Deposit,
                    Amount = openingBalance,
                    BalanceAfter = account.Balance,
                    Description = "Opening balance"
                });
                await _transactionRepository.SaveChangesAsync();
            }

            return (true, null, account);
        }

        private async Task<string> GenerateUniqueAccountNumberAsync()
        {
            string candidate;
            do
            {
                var suffix = DateTime.UtcNow.Ticks.ToString();
                candidate = "AC" + suffix.Substring(suffix.Length - 10);
            }
            while (await _accountRepository.AccountNumberExistsAsync(candidate));

            return candidate;
        }
    }
}
