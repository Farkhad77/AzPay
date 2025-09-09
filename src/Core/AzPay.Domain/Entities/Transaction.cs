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
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }

        // --- BankAccount tərəfi ---
        public Guid? FromAccountId { get; set; }
        public BankAccount? FromAccount { get; set; }

        public Guid? ToAccountId { get; set; }
        public BankAccount? ToAccount { get; set; }

        // --- Card tərəfi ---
        public Guid? FromCardId { get; set; }
        public Card? FromCard { get; set; }

        public Guid? ToCardId { get; set; }
        public Card? ToCard { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }
    }
}
