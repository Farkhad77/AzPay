using AzPay.Application.DTOs.CreditDTOs;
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
        Task<bool> DeleteAsync(Guid id);
        Task<bool> UpdateAsync(CreditUpdateDto dto);
        Task<List<CreditDto>> GetAllAsync();
        Task<CreditDto> GetByIdAsync(Guid id);
        Task<List<CreditDto>> GetByUserIdAsync(string userId);
        Task<Credit> CreateAsync(CreditCreateDto dto);
    }
}
