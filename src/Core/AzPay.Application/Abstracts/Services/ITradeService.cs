using AzPay.Application.DTOs.TradeDTOs;
using AzPay.Application.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface ITradeService
    {
        Task<TradeResponseDto> BuyTradeAsync(string userId, TradeBuyRequestDto dto);
        Task<TradeResponseDto> SellTradeAsync(string userId, TradeSellRequestDto dto);
        Task<IEnumerable<TradeResponseDto>> GetMyTradesAsync(string userId);
        Task<bool> AddFundsFromCardAsync(string userId, AddFundsFromCardDto dto);
        Task<bool> AddFundsFromBankAsync(string userId, AddFundsFromBankDto dto);
        Task<BaseResponse<bool>> DeleteTradeAsync(Guid tradeId);
        Task<BaseResponse<PagedResponse<TradeDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<TradeDto>> GetByIdAsync(Guid tradeId);



    }
}
