using BankingManagementSystem.Models;

namespace BankingManagementSystem.Services
{
    public interface IAuthService
    {
        Task<User?> ValidateUserAsync(string username, string password);
    }
}
