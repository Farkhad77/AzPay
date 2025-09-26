using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CreditDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using AzPay.Persistence.Contexts;
using AzPay.Persistence.Repositories;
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
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<BankAccount> _bankAccountRepository;

        public CreditService(IRepository<Credit> creditRepository,
            IRepository<Card> cardRepository,
            IRepository<BankAccount> bankAccountRepository)
        {
            _creditRepository = creditRepository;
            _cardRepository = cardRepository;
            _bankAccountRepository = bankAccountRepository;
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

        public async Task<BaseResponse<PagedResponse<CreditDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _creditRepository.GetAll();

            var totalRecords = await query.CountAsync();

            var credits = await query
                .OrderByDescending(c => c.IssuedAtUtc) // ən son verilən krediti önə çəkmək üçün
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CreditDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    IssuedAtUtc = c.IssuedAtUtc,
                    TotalAmount = c.TotalAmount,
                    PayableAmount = c.PayableAmount
                })
                .ToListAsync();

            if (!credits.Any())
                return new BaseResponse<PagedResponse<CreditDto>>("No credits found", HttpStatusCode.NotFound);

            var pagedResponse = new PagedResponse<CreditDto>(credits, totalRecords, pageNumber, pageSize);

            return new BaseResponse<PagedResponse<CreditDto>>(pagedResponse, "Credits retrieved successfully", HttpStatusCode.OK);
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
        public async Task<BaseResponse<bool>> PayCreditAsync(CreditPaymentDto dto, string userId)
        {
            var credit = await _creditRepository.GetByIdAsync(dto.CreditId);
            if (credit == null)
                return new BaseResponse<bool>("Credit not found", HttpStatusCode.NotFound);

            if (credit.PayableAmount <= 0)
                return new BaseResponse<bool>("Credit is already fully paid", HttpStatusCode.BadRequest);

            if (dto.Amount <= 0)
                return new BaseResponse<bool>("Invalid amount", HttpStatusCode.BadRequest);

            if (dto.Amount > credit.PayableAmount)
                return new BaseResponse<bool>("Payment exceeds payable amount", HttpStatusCode.BadRequest);

            // BankAccount ilə ödəniş
            if (dto.BankAccountId.HasValue)
            {
                var bankAccount = await _bankAccountRepository.GetByIdAsync(dto.BankAccountId.Value);
                if (bankAccount == null || bankAccount.UserId != userId)
                    return new BaseResponse<bool>("Bank account not found or not owned by user", HttpStatusCode.Forbidden);

                if (bankAccount.Balance < dto.Amount)
                    return new BaseResponse<bool>("Insufficient balance", HttpStatusCode.BadRequest);

                bankAccount.Balance -= dto.Amount;
                _bankAccountRepository.Update(bankAccount);
            }
            // Card ilə ödəniş
            else if (dto.CardId.HasValue)
            {
                var card = await _cardRepository.GetByIdAsync(dto.CardId.Value);
                if (card == null || card.UserId != userId)
                    return new BaseResponse<bool>("Card not found or not owned by user", HttpStatusCode.Forbidden);

                if (card.Balance < dto.Amount)
                    return new BaseResponse<bool>("Insufficient balance", HttpStatusCode.BadRequest);

                card.Balance -= dto.Amount;
                _cardRepository.Update(card);
            }
            else
            {
                return new BaseResponse<bool>("Either BankAccountId or CardId must be provided", HttpStatusCode.BadRequest);
            }

            // Credit borcunu azalt
            credit.PayableAmount -= dto.Amount;
            _creditRepository.Update(credit);

            await _creditRepository.SaveChangeAsync();
            await _bankAccountRepository.SaveChangeAsync();
            await _cardRepository.SaveChangeAsync();

            return new BaseResponse<bool>(true, "Payment successful", HttpStatusCode.OK);
        }

    }

}
