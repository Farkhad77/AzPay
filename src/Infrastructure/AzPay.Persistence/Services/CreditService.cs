using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CreditDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using AzPay.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class CreditService : ICreditService
    {
        private readonly IRepository<Credit> _creditRepository;

        public CreditService(IRepository<Credit> creditRepository)
        {
            _creditRepository = creditRepository;
        }

        public async Task<BaseResponse<Credit>> CreateAsync(CreditCreateDto dto)
        {
            var credit = new Credit
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                IssuedAtUtc = DateTime.UtcNow,
                TotalAmount = dto.TotalAmount,
                PayableAmount = dto.TotalAmount,
                LastInterestAppliedDate = DateTime.UtcNow.Date
            };

            await _creditRepository.AddAsync(credit);
            await _creditRepository.SaveChangeAsync();

            return new BaseResponse<Credit>(credit, "Credit created successfully", HttpStatusCode.Created);
        }

        public async Task<BaseResponse<bool>> DeleteAsync(Guid id)
        {
            var credit = await _creditRepository.GetByIdAsync(id);
            if (credit == null)
                return new BaseResponse<bool>("Credit not found", HttpStatusCode.NotFound);

            _creditRepository.Delete(credit);
            await _creditRepository.SaveChangeAsync();

            return new BaseResponse<bool>(true, "Credit deleted successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<bool>> UpdateAsync(CreditUpdateDto dto)
        {
            var credit = await _creditRepository.GetByIdAsync(dto.Id);
            if (credit == null)
                return new BaseResponse<bool>("Credit not found", HttpStatusCode.NotFound);

            credit.TotalAmount = dto.TotalAmount;
            credit.PayableAmount = dto.PayableAmount;

            _creditRepository.Update(credit);
            await _creditRepository.SaveChangeAsync();

            return new BaseResponse<bool>(true, "Credit updated successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<CreditDto>>> GetAllAsync()
        {
            var credits = await _creditRepository.GetAll()
                .Select(c => new CreditDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    IssuedAtUtc = c.IssuedAtUtc,
                    TotalAmount = c.TotalAmount,
                    PayableAmount = c.PayableAmount
                }).ToListAsync();

            if (!credits.Any())
                return new BaseResponse<List<CreditDto>>("No credits found", HttpStatusCode.NotFound);

            return new BaseResponse<List<CreditDto>>(credits, "Credits retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<CreditDto>> GetByIdAsync(Guid id)
        {
            var credit = await _creditRepository.GetByIdAsync(id);
            if (credit == null)
                return new BaseResponse<CreditDto>("Credit not found", HttpStatusCode.NotFound);

            var creditDto = new CreditDto
            {
                Id = credit.Id,
                UserId = credit.UserId,
                IssuedAtUtc = credit.IssuedAtUtc,
                TotalAmount = credit.TotalAmount,
                PayableAmount = credit.PayableAmount
            };

            return new BaseResponse<CreditDto>(creditDto, "Credit retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<CreditDto>>> GetByUserIdAsync(string userId)
        {
            var credits = await _creditRepository.GetByFiltered(c => c.UserId == userId)
                .Select(c => new CreditDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    IssuedAtUtc = c.IssuedAtUtc,
                    TotalAmount = c.TotalAmount,
                    PayableAmount = c.PayableAmount
                }).ToListAsync();

            if (!credits.Any())
                return new BaseResponse<List<CreditDto>>("No credits found for this user", HttpStatusCode.NotFound);

            return new BaseResponse<List<CreditDto>>(credits, "User credits retrieved successfully", HttpStatusCode.OK);
        }
    }

}
