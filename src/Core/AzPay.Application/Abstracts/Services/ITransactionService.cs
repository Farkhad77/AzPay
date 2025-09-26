using AzPay.Application.DTOs.TransactionDTOs;
using AzPay.Application.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface ITransactionService
    {
        Task<BaseResponse<PagedResponse<TransactionDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<TransactionDto>> GetByIdAsync(Guid id);
        Task<BaseResponse<List<TransactionDto>>> GetByCardIdAsync(Guid cardId);
        Task<BaseResponse<List<TransactionDto>>> GetMyTransactionsByCardIdAsync(Guid cardId, string userId);
        Task<BaseResponse<List<TransactionDto>>> GetByAccountIdAsync(Guid accountId);
        Task<BaseResponse<List<TransactionDto>>> GetMyTransactionsByAccountIdAsync(Guid accountId, string userId);
        Task<BaseResponse<List<TransactionDto>>> GetTransactionsByUserIdAsync(string userId);
        Task<BaseResponse<TransactionDto>> TransferAccountToAccountAsync(TransactionBankAccountTransferDto dto, string userId);
        Task<BaseResponse<TransactionDto>> CardWithdrawAsync(TransactionCardWithdrawDto dto, string userId);
        Task<BaseResponse<TransactionDto>> DepositToBankAccountAsync(TransactionDepositBankAccountDto dto, string userId);
        Task<BaseResponse<TransactionDto>> DepositToCardAsync(TransactionDepositCardDto dto, string userId);
        Task<BaseResponse<string>> RequestCardToCardTransferAsync(string userId, string fromCardNumber, string toCardNumber, decimal amount);
        Task<BaseResponse<string>> ConfirmCardToCardTransferAsync(string email, string otp);
    }
}
