using BankingManagementSystem.Repositories;
using BankingManagementSystem.ViewModels;

namespace BankingManagementSystem.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public DashboardService(
            ICustomerRepository customerRepository,
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository)
        {
            _customerRepository = customerRepository;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<DashboardViewModel> GetAdminDashboardAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            var accounts = await _accountRepository.GetAllAsync();
            var recent = await _transactionRepository.GetRecentAsync(10);

            return new DashboardViewModel
            {
                TotalCustomers = customers.Count(),
                TotalAccounts = accounts.Count(),
                TotalBalance = accounts.Sum(a => a.Balance),
                RecentTransactions = recent.ToList(),
                IsCustomerView = false
            };
        }

        public async Task<DashboardViewModel> GetCustomerDashboardAsync(int customerId)
        {
            var accounts = (await _accountRepository.GetByCustomerIdAsync(customerId)).ToList();
            var accountIds = accounts.Select(a => a.Id).ToHashSet();

            var recent = await _transactionRepository.GetRecentAsync(50);
            var myRecent = recent.Where(t => accountIds.Contains(t.AccountId)).Take(10).ToList();

            return new DashboardViewModel
            {
                TotalCustomers = 1,
                TotalAccounts = accounts.Count,
                TotalBalance = accounts.Sum(a => a.Balance),
                RecentTransactions = myRecent,
                IsCustomerView = true,
                MyAccounts = accounts
            };
        }
    }
}
