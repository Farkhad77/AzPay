using AzPay.Application.DTOs.CardDTOs;
using AzPay.Application.DTOs.TransactionDTOs;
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
        Task<BaseResponse<PagedResponse<CardDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<CardDto>> GetByIdAsync(Guid id);
        Task<BaseResponse<List<CardDto>>> GetByBankAccountIdAsync(Guid bankAccountId);
        Task<BaseResponse<List<CardDto>>> GetByUserIdAsync(string userId);
        Task<BaseResponse<List<CardDto>>> GetMyCardsAsync(string userId);
        Task<BaseResponse<CardDto>> GetByCardNumberAsync(string cardNumber);
        Task<BaseResponse<string>> DeleteAsync(Guid id);
        Task<BaseResponse<string>> BlockAsync(Guid cardId);
        Task<BaseResponse<string>> BlockMyCardAsync(Guid cardId, string userId);
        Task<BaseResponse<string>> UpdatePinCodeAsync(Guid cardId, string userId, string newPinCode);
        Task<BaseResponse<List<TransactionDto>>> GetMyCardTransactionsAsync(Guid cardId, string userId);
        Task<BaseResponse<PagedResponse<TransactionDto>>> GetCardTransactionsForAdminAsync(
        Guid cardId,
        int pageNumber = 1,
        int pageSize = 10);
    }

}
