using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TradeDTOs
{
    public class TradeDto
    {
        public string Symbol { get; set; }  // Məs: "BTC" və ya "AAPL"
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
