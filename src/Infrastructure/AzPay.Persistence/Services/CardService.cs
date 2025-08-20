using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CardDTOs;
using AzPay.Application.Shared;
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
    public class CardService : ICardService
    {
        private readonly AzPayDbContext _context;

        public CardService(AzPayDbContext context)
        {
            _context = context;
        }

        public async Task<BaseResponse<List<CardDto>>> GetAllAsync()
        {
            var cards = await _context.Cards.AsNoTracking()
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    UserId = c.UserId
                })
                .ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("No cards found", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>(cards,"Cards", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<CardDto>> GetByIdAsync(Guid id)
        {
            var card = await _context.Cards.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    UserId = c.UserId
                })
                .FirstOrDefaultAsync();

            if (card == null)
                return new BaseResponse<CardDto>("Card not found", HttpStatusCode.NotFound);

            return new BaseResponse<CardDto>("Card: ",card, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<CardDto>>> GetByBankAccountIdAsync(Guid bankAccountId)
        {
            var cards = await _context.Cards.AsNoTracking()
                .Where(c => c.BankAccountId == bankAccountId)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    UserId = c.UserId
                })
                .ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("No cards found for this BankAccount", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>("Cards: ", cards, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<CardDto>>> GetByUserIdAsync(string userId)
        {
            var cards = await _context.Cards
                .AsNoTracking()
                .Where(c => c.BankAccount.UserId == userId) // BankAccount ilə join
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt
                })
                .ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("No cards found for this user", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>("Cards: ", cards, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<CardDto>>> GetMyCardsAsync(string userId)
        {
            var cards = await _context.Cards
                .AsNoTracking()
                .Where(c => c.BankAccount.UserId == userId) // BankAccount.UserId ilə yoxlayırıq
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt
                })
                .ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("You have no cards", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>("User Cards: ", cards, HttpStatusCode.OK);
        }
    }
}
