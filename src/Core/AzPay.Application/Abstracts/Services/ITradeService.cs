using AzPay.Application.DTOs.TradeDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface ITradeService
    {
        Task<bool> BuyAsync(string userId, TradeDto dto);
        Task<bool> SellAsync(string userId, string symbol, decimal quantity);
    }
}
