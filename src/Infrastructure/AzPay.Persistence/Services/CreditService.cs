using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CreditDTOs;
using AzPay.Domain.Entities;
using AzPay.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class CreditService: ICreditService
    {
        private readonly AzPayDbContext _context;

        public CreditService(AzPayDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var credit = await _context.Credits.FindAsync(id);
            if (credit is null)
                return false;

            _context.Credits.Remove(credit);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(CreditUpdateDto dto)
        {
            var credit = await _context.Credits.FindAsync(dto.Id);
            if (credit is null)
                return false;

            credit.TotalAmount = dto.TotalAmount;
            credit.PayableAmount = dto.PayableAmount;

            _context.Credits.Update(credit);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<List<CreditDto>> GetAllAsync()
        {
            return await _context.Credits
                .Select(c => new CreditDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    IssuedAtUtc = c.IssuedAtUtc,
                    TotalAmount = c.TotalAmount,
                    PayableAmount = c.PayableAmount
                })
                .ToListAsync();
        }

        public async Task<CreditDto> GetByIdAsync(Guid id)
        {
            var credit = await _context.Credits.FindAsync(id);
            if (credit == null) return null;

            return new CreditDto
            {
                Id = credit.Id,
                UserId = credit.UserId,
                IssuedAtUtc = credit.IssuedAtUtc,
                TotalAmount = credit.TotalAmount,
                PayableAmount = credit.PayableAmount
            };
        }

        public async Task<List<CreditDto>> GetByUserIdAsync(string userId)
        {
            return await _context.Credits
                .Where(c => c.UserId == userId)
                .Select(c => new CreditDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    IssuedAtUtc = c.IssuedAtUtc,
                    TotalAmount = c.TotalAmount,
                    PayableAmount = c.PayableAmount
                })
                .ToListAsync();
        }
        public async Task<Credit> CreateAsync(CreditCreateDto dto)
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

            _context.Credits.Add(credit);
            await _context.SaveChangesAsync();
            return credit;
        }
    }
}
