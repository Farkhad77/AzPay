using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class BankAccount: BaseEntity
    {
        
        public string IBAN { get; set; } = null!;
        public decimal Balance { get; set; } = 0;
        public BankAccountStatus Status { get; set; } = BankAccountStatus.Active;
        public string UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relations
        public ICollection<Transaction> SentTransactions { get; set; } = new List<Transaction>();
        public ICollection<Transaction> ReceivedTransactions { get; set; } = new List<Transaction>();
        public ICollection<Card> Cards { get; set; } = new List<Card>();
    }
}
