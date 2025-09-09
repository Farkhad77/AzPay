using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TradeDTOs
{
    public record class TradeBuyRequestDto
    {
        public string Symbol { get; set; }
        public decimal Quantity { get; set; }
    }
}
