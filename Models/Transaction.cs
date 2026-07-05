using System.ComponentModel.DataAnnotations.Schema;

namespace BankingManagementSystem.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public int AccountId { get; set; }
        public Account? Account { get; set; }

        public TransactionType Type { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BalanceAfter { get; set; }

        // For transfers, points at the other side of the transfer.
        public int? RelatedAccountId { get; set; }

        public string? Description { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    }
}
