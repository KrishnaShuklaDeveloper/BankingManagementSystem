namespace BankingManagementSystem.Models
{
    public enum UserRole
    {
        Admin,
        Customer
    }

    public enum AccountType
    {
        Savings,
        Current
    }

    public enum AccountStatus
    {
        Active,
        Inactive,
        Closed
    }

    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        TransferIn,
        TransferOut
    }
}
