using BankingManagementSystem.Models;

namespace BankingManagementSystem.Services
{
    public interface IAccountService
    {
        Task<IEnumerable<Account>> GetAllAsync();
        Task<Account?> GetByIdAsync(int id);
        Task<IEnumerable<Account>> GetByCustomerIdAsync(int customerId);
        Task<(bool Success, string? Error, Account? Account)> CreateAccountAsync(int customerId, AccountType type, decimal openingBalance);
    }
}
