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
        Task<BaseResponse<DepositAccount>> CreateDepositAsync(CreateDepositDto dto, string userId);
    }
}
