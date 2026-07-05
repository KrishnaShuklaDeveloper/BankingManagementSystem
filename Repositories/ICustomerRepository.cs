using BankingManagementSystem.Models;

namespace BankingManagementSystem.Repositories
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<IEnumerable<Customer>> SearchAsync(string? term);
        Task<Customer?> GetWithAccountsAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    }
}
