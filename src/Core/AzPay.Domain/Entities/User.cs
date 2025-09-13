using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class User : IdentityUser
    {
        public string PersonalNO { get; set; } = null!;
        public string FullName { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
        public ICollection<Card> Cards { get; set; } = new List<Card>();
        public ICollection<Credit> Credits { get; set; } = new List<Credit>();
        public decimal TradeBalance { get; set; } = 0m; // Trading üçün istifadə edilən balans
        public DateTime? LastLoginDate { get; set; }
        public ICollection<Trade> Trades { get; set; } = new List<Trade>();
        public ICollection<PortfolioAsset> PortfolioAssets { get; set; } = new List<PortfolioAsset>();
        public ICollection<DepositAccount> DepositAccounts { get; set; } = new List<DepositAccount>();
    }
}
