using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TradeDTOs
{
    public record class TradeResponseDto
    {
        public Guid TradeId { get; set; }
        public string Symbol { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime TradeDate { get; set; }
        public TradeType Type { get; set; }
        public decimal? ProfitLoss { get; set; }
        public TradeStatus Status { get; set; }
    }
}
