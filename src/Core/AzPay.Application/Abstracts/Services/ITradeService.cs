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
        Task<TradeResponseDto> ExecuteTradeAsync(string userId, TradeRequestDto dto);
        Task<IEnumerable<TradeResponseDto>> GetMyTradesAsync(string userId);
        Task<bool> AddFundsFromCardAsync(string userId, AddFundsFromCardDto dto);
        Task<bool> AddFundsFromBankAsync(string userId, AddFundsFromBankDto dto);
        Task<BaseResponse<bool>> DeleteTradeAsync(Guid tradeId);
         Task<BaseResponse<List<TradeDto>>> GetAllAsync();
        Task<BaseResponse<TradeDto>> GetByIdAsync(Guid tradeId);



    }
}
