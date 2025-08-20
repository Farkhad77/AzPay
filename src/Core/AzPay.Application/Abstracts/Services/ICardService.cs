using AzPay.Application.DTOs.CardDTOs;
using AzPay.Application.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface ICardService
    {
        Task<BaseResponse<List<CardDto>>> GetAllAsync();
        Task<BaseResponse<CardDto>> GetByIdAsync(Guid id);
        Task<BaseResponse<List<CardDto>>> GetByBankAccountIdAsync(Guid bankAccountId);
        Task<BaseResponse<List<CardDto>>> GetByUserIdAsync(string userId);
        Task<BaseResponse<List<CardDto>>> GetMyCardsAsync(string userId);
    }
}
