using BankingManagementSystem.Models;

namespace BankingManagementSystem.Services
{
    public interface ITransactionService
    {
        Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId);
        Task<IEnumerable<Transaction>> GetRecentAsync(int count);
        Task<IEnumerable<Transaction>> GetAllAsync();
        Task<(bool Success, string? Error)> DepositAsync(int accountId, decimal amount, string? description);
        Task<(bool Success, string? Error)> WithdrawAsync(int accountId, decimal amount, string? description);
        Task<(bool Success, string? Error)> TransferAsync(int fromAccountId, int toAccountId, decimal amount, string? description);
    }
}
