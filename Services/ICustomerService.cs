using BankingManagementSystem.Models;
using BankingManagementSystem.ViewModels;

namespace BankingManagementSystem.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> SearchAsync(string? term);
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetWithAccountsAsync(int id);
        Task<(bool Success, string? Error)> CreateAsync(CustomerFormViewModel model);
        Task<(bool Success, string? Error)> UpdateAsync(CustomerFormViewModel model);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }
}
