using BankingManagementSystem.Data;
using BankingManagementSystem.Models;
using BankingManagementSystem.Repositories;

namespace BankingManagementSystem.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public TransactionService(
            ApplicationDbContext context,
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository)
        {
            _context = context;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId) => _transactionRepository.GetByAccountIdAsync(accountId);

        public Task<IEnumerable<Transaction>> GetRecentAsync(int count) => _transactionRepository.GetRecentAsync(count);

        public Task<IEnumerable<Transaction>> GetAllAsync() => _transactionRepository.GetAllWithAccountAsync();

        public async Task<(bool Success, string? Error)> DepositAsync(int accountId, decimal amount, string? description)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");

            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return (false, "Account not found.");
            if (account.Status != AccountStatus.Active) return (false, "Account is not active.");

            account.Balance += amount;
            _accountRepository.Update(account);

            await _transactionRepository.AddAsync(new Transaction
            {
                AccountId = account.Id,
                Type = TransactionType.Deposit,
                Amount = amount,
                BalanceAfter = account.Balance,
                Description = string.IsNullOrWhiteSpace(description) ? "Cash deposit" : description
            });

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> WithdrawAsync(int accountId, decimal amount, string? description)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");

            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null) return (false, "Account not found.");
            if (account.Status != AccountStatus.Active) return (false, "Account is not active.");

            if (account.Balance - amount < 0)
                return (false, "Insufficient funds. This withdrawal would result in a negative balance.");

            account.Balance -= amount;
            _accountRepository.Update(account);

            await _transactionRepository.AddAsync(new Transaction
            {
                AccountId = account.Id,
                Type = TransactionType.Withdrawal,
                Amount = amount,
                BalanceAfter = account.Balance,
                Description = string.IsNullOrWhiteSpace(description) ? "Cash withdrawal" : description
            });

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> TransferAsync(int fromAccountId, int toAccountId, decimal amount, string? description)
        {
            if (amount <= 0) return (false, "Amount must be greater than zero.");
            if (fromAccountId == toAccountId) return (false, "Source and destination accounts must be different.");

            var fromAccount = await _accountRepository.GetByIdAsync(fromAccountId);
            var toAccount = await _accountRepository.GetByIdAsync(toAccountId);

            if (fromAccount == null || toAccount == null) return (false, "One or both accounts were not found.");
            if (fromAccount.Status != AccountStatus.Active || toAccount.Status != AccountStatus.Active)
                return (false, "Both accounts must be active.");

            if (fromAccount.Balance - amount < 0)
                return (false, "Insufficient funds in the source account.");

            await using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                fromAccount.Balance -= amount;
                toAccount.Balance += amount;

                _accountRepository.Update(fromAccount);
                _accountRepository.Update(toAccount);

                await _transactionRepository.AddAsync(new Transaction
                {
                    AccountId = fromAccount.Id,
                    Type = TransactionType.TransferOut,
                    Amount = amount,
                    BalanceAfter = fromAccount.Balance,
                    RelatedAccountId = toAccount.Id,
                    Description = string.IsNullOrWhiteSpace(description) ? $"Transfer to {toAccount.AccountNumber}" : description
                });

                await _transactionRepository.AddAsync(new Transaction
                {
                    AccountId = toAccount.Id,
                    Type = TransactionType.TransferIn,
                    Amount = amount,
                    BalanceAfter = toAccount.Balance,
                    RelatedAccountId = fromAccount.Id,
                    Description = string.IsNullOrWhiteSpace(description) ? $"Transfer from {fromAccount.AccountNumber}" : description
                });

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();
                return (true, null);
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                return (false, "The transfer could not be completed. Please try again.");
            }
        }
    }
}
