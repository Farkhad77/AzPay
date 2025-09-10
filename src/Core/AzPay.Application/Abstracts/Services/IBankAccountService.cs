using AzPay.Application.DTOs.BankAccountDTOs;
using AzPay.Application.DTOs.TransactionDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface IBankAccountService
    {
        Task<BaseResponse<BankAccountDto>> CreateAsync(BankAccountCreateDto dto);
        Task<BaseResponse<bool>> DeleteAsync(BankAccountDeleteDto dto);
        Task<BaseResponse<List<BankAccountDto>>> GetAllAsync();
        Task<BaseResponse<BankAccountDto>> GetByIdAsync(Guid id);
        Task<BaseResponse<List<BankAccountDto>>> GetByUserIdAsync(string userId);
        Task<BaseResponse<string>> WithdrawAsync(string userId, BankAccountWithdrawDto dto);
        Task<BaseResponse<string>> OrderCardAsync(BankAccountOrderCardDto dto, string userId);
        Task<BaseResponse<string>> ApproveCardAsync(BankAccountApproveCardDto dto);
        Task<BaseResponse<string>> FreezeBankAccountAsync(Guid accountId);
        Task<BaseResponse<string>> UnfreezeBankAccountAsync(Guid accountId);
        Task<BaseResponse<List<TransactionDto>>> ViewOwnTransactionAsync(string userId);
        Task<BaseResponse<List<BankAccountDto>>> GetMyBankAccountsAsync(string userId);
    }
}
