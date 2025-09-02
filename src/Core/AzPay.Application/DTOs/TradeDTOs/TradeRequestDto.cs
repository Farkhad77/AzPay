using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TradeDTOs
{
    public record class TradeRequestDto
    {
        public string Symbol { get; set; }   // AAPL, BTC
        public decimal Quantity { get; set; }
        public TradeType Type { get; set; }  // Buy/Sell
    }
}
