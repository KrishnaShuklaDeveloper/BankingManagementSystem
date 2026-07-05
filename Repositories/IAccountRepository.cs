using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public interface IAccountRepository : IRepository<Account>
    {
        Task<Account?> GetByAccountNumberAsync(string accountNumber);
        Task<IEnumerable<Account>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Account>> GetAllWithCustomerAsync();
        Task<Account?> GetByIdWithCustomerAsync(int id);
        Task<bool> AccountNumberExistsAsync(string accountNumber);
    }
}
