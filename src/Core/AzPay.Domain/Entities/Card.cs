using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class Card:BaseEntity
    {
        public string CardNumber { get; set; } = null!;
        public DateTime ExpiryDate { get; set; }  // MM/YY format
        public string CVV { get; set; } = null!;
        public CardStatus Status { get; set; } = CardStatus.Pending; // default olaraq Pending
        public string PinCode { get; set; }  = null!; // 4 rəqəmli PIN kodu

        public bool IsBlocked { get; set; } = false;
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

        public Guid BankAccountId { get; set; }
        public BankAccount BankAccount { get; set; } = null!;

        public string UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
