using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CardDTOs;
using AzPay.Application.Shared;
using AzPay.Application.Shared.Helpers;
using AzPay.Domain.Enums;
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
                    UserId = c.UserId,
                    Balance=c.Balance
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
                    UserId = c.UserId,
                    Balance = c.Balance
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
                    UserId = c.UserId,
                    Balance = c.Balance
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
                    CreatedAt = (DateTime)c.CreatedAt,
                    Balance = c.Balance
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
                    CreatedAt = (DateTime)c.CreatedAt,
                    Balance = c.Balance
                })
                .ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("You have no cards", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>("User Cards: ", cards, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<CardDto>> GetByCardNumberAsync(string cardNumber)
        {
            var card = await _context.Cards
                .AsNoTracking()
                .Where(c => c.CardNumber == cardNumber)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    UserId = c.UserId,
                    Balance = c.Balance
                })
                .FirstOrDefaultAsync();

            if (card == null)
                return new BaseResponse<CardDto>("Card not found", HttpStatusCode.NotFound);

            return new BaseResponse<CardDto>("Card Info:" ,card, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string>> DeleteAsync(Guid id)
        {
            var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == id);
            if (card == null)
                return new BaseResponse<string>("Card not found", HttpStatusCode.NotFound);

            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();

            return new BaseResponse<string>("Card deleted successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string>> BlockAsync(Guid cardId)
        {
            var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId);
            if (card == null)
                return new BaseResponse<string>("Card not found", HttpStatusCode.NotFound);

            if (card.Status == CardStatus.Blocked)
                return new BaseResponse<string>("Card is already blocked", HttpStatusCode.BadRequest);

            card.Status = CardStatus.Blocked;
            await _context.SaveChangesAsync();

            return new BaseResponse<string>("Card blocked successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string>> BlockMyCardAsync(Guid cardId, string userId)
        {
            var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId && c.UserId == userId);
            if (card == null)
                return new BaseResponse<string>("Card not found or not yours", HttpStatusCode.Forbidden);

            if (card.Status == CardStatus.Blocked)
                return new BaseResponse<string>("Card is already blocked", HttpStatusCode.BadRequest);

            card.Status = CardStatus.Blocked;
            await _context.SaveChangesAsync();

            return new BaseResponse<string>("Your card has been blocked successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string>> UpdatePinCodeAsync(Guid cardId, string userId, string newPinCode)
        {
            var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId && c.UserId == userId);
            if (card == null)
                return new BaseResponse<string>("Card not found or not yours", HttpStatusCode.Forbidden);

            // PIN code validation: exactly 4 digits
            if (string.IsNullOrWhiteSpace(newPinCode) || !System.Text.RegularExpressions.Regex.IsMatch(newPinCode, @"^\d{4}$"))
                return new BaseResponse<string>("Pin code must be exactly 4 digits", HttpStatusCode.BadRequest);

            // 🔐 Yeni PIN kod hash + salt ilə saxlanılır
            card.PinCode = PinHelper.HashPin(newPinCode);

            await _context.SaveChangesAsync();

            return new BaseResponse<string>("Pin code updated successfully", HttpStatusCode.OK);
        }
    }
}
