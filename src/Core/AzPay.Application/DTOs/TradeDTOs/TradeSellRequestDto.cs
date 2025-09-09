using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TradeDTOs
{
    public record class TradeSellRequestDto
    {
        public Guid TradeId { get; set; }
    }
}
