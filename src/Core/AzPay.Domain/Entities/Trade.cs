using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class Trade: BaseEntity
    {
        public string UserId { get; set; }
        public User User { get; set; }

        public Guid AssetId { get; set; }
        public Asset Asset { get; set; }

        public decimal Quantity { get; set; }
        public decimal Price { get; set; }   // Alış/Satış zamanı qiymət
        public DateTime TradeDate { get; set; }
        public TradeType Type { get; set; }  // Buy/Sell
        public decimal? ProfitLoss { get; set; } // Yalnız Sell zamanı dolacaq
        public TradeStatus Status { get; set; } = TradeStatus.Completed;

        public string ReferenceCode { get; set; } = Guid.NewGuid().ToString();
    }
}
