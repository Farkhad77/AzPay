using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.DTOs.CreditDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface ICreditService
    {
        Task<BaseResponse<Credit>> CreateAsync(CreditCreateDto dto);
        Task<BaseResponse<bool>> DeleteAsync(Guid id);
        Task<BaseResponse<bool>> UpdateAsync(CreditUpdateDto dto);
        Task<BaseResponse<PagedResponse<CreditDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<CreditDto>> GetByIdAsync(Guid id);
        Task<BaseResponse<List<CreditDto>>> GetByUserIdAsync(string userId);
        Task<BaseResponse<bool>> PayCreditAsync(CreditPaymentDto dto, string userId);
    }
}
