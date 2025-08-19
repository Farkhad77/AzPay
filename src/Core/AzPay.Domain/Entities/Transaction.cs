using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class Transaction:BaseEntity
    {
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; } 

        public Guid FromAccountId { get; set; }
        public BankAccount FromAccount { get; set; } = null!;

        public Guid? ToAccountId { get; set; } // Optional for Deposit/Withdraw
        public BankAccount? ToAccount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }
    }
}
