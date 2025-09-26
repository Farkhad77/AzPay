using AzPay.Application.DTOs.DepositAccountDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface IDepositService
    {
        Task<BaseResponse<DepositAccount>> CreateDepositAsync(DepositAccountCreateDto dto, string userId);
        Task<BaseResponse<decimal>> WithdrawDepositAsync(Guid depositaccountId, string userId);
        Task<BaseResponse<PagedResponse<DepositAccount>>> GetAllDepositsAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<DepositAccount>> GetDepositByIdAsync(Guid depositId);
        Task<BaseResponse<IEnumerable<DepositAccount>>> GetDepositsByUserIdAsync(string userId);
        Task<BaseResponse<IEnumerable<DepositAccount>>> GetMyDepositsAsync(string userId);
     }
}
