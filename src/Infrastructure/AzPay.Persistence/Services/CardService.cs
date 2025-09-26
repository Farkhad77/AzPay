using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CardDTOs;
using AzPay.Application.Shared;
using AzPay.Application.Shared.Helpers;
using AzPay.Domain.Entities;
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
        private readonly IRepository<Card> _cardRepository;

        public CardService(IRepository<Card> cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<BaseResponse<PagedResponse<CardDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _cardRepository.GetAll();

            var totalRecords = await query.CountAsync();

            var cards = await query
                .OrderBy(c => c.CreatedAt) // optional sıralama
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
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
                return new BaseResponse<PagedResponse<CardDto>>("No cards found", HttpStatusCode.NotFound);

            var pagedResponse = new PagedResponse<CardDto>(cards, totalRecords, pageNumber, pageSize);

            return new BaseResponse<PagedResponse<CardDto>>(pagedResponse, "Cards retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<CardDto>> GetByIdAsync(Guid id)
        {
            var card = await _cardRepository.GetByFiltered(c => c.Id == id)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    UserId = c.UserId,
                    Balance = c.Balance
                }).FirstOrDefaultAsync();

            if (card == null)
                return new BaseResponse<CardDto>("Card not found", HttpStatusCode.NotFound);

            return new BaseResponse<CardDto>(card, "Card retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<CardDto>>> GetByBankAccountIdAsync(Guid bankAccountId)
        {
            var cards = await _cardRepository.GetByFiltered(c => c.BankAccountId == bankAccountId)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    UserId = c.UserId,
                    Balance = c.Balance
                }).ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("No cards found for this bank account", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>(cards, "Cards retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<CardDto>>> GetByUserIdAsync(string userId)
        {
            var cards = await _cardRepository.GetByFiltered(c => c.UserId == userId)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    Balance = c.Balance
                }).ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("No cards found for this user", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>(cards, "User cards retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<CardDto>>> GetMyCardsAsync(string userId)
        {
            var cards = await _cardRepository.GetByFiltered(c => c.UserId == userId)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    Balance = c.Balance
                }).ToListAsync();

            if (!cards.Any())
                return new BaseResponse<List<CardDto>>("You have no cards", HttpStatusCode.NotFound);

            return new BaseResponse<List<CardDto>>(cards, "User cards retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<CardDto>> GetByCardNumberAsync(string cardNumber)
        {
            var card = await _cardRepository.GetByFiltered(c => c.CardNumber == cardNumber)
                .Select(c => new CardDto
                {
                    Id = c.Id,
                    CardNumber = c.CardNumber,
                    Status = c.Status,
                    BankAccountId = c.BankAccountId,
                    CreatedAt = (DateTime)c.CreatedAt,
                    UserId = c.UserId,
                    Balance = c.Balance
                }).FirstOrDefaultAsync();

            if (card == null)
                return new BaseResponse<CardDto>("Card not found", HttpStatusCode.NotFound);

            return new BaseResponse<CardDto>( "Card info retrieved successfully",card ,HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> DeleteAsync(Guid id)
        {
            var card = await _cardRepository.GetByIdAsync(id);
            if (card == null)
                return new BaseResponse<string>("Card not found", HttpStatusCode.NotFound);

            _cardRepository.Delete(card);
            await _cardRepository.SaveChangeAsync();

            return new BaseResponse<string>("Card deleted successfully",  HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> BlockAsync(Guid cardId)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);
            if (card == null)
                return new BaseResponse<string>("Card not found", HttpStatusCode.NotFound);

            if (card.Status == CardStatus.Blocked)
                return new BaseResponse<string>("Card is already blocked", HttpStatusCode.BadRequest);

            card.Status = CardStatus.Blocked;
            _cardRepository.Update(card);
            await _cardRepository.SaveChangeAsync();

            return new BaseResponse<string>("Card blocked successfully",  HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> BlockMyCardAsync(Guid cardId, string userId)
        {
            var card = await _cardRepository.GetByFiltered(c => c.Id == cardId && c.UserId == userId)
                .FirstOrDefaultAsync();

            if (card == null)
                return new BaseResponse<string>("Card not found or not yours", HttpStatusCode.Forbidden);

            if (card.Status == CardStatus.Blocked)
                return new BaseResponse<string>("Card is already blocked", HttpStatusCode.BadRequest);

            card.Status = CardStatus.Blocked;
            _cardRepository.Update(card);
            await _cardRepository.SaveChangeAsync();

            return new BaseResponse<string>("Your card has been blocked successfully",  HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> UpdatePinCodeAsync(Guid cardId, string userId, string newPinCode)
        {
            var card = await _cardRepository.GetByFiltered(c => c.Id == cardId && c.UserId == userId)
                .FirstOrDefaultAsync();

            if (card == null)
                return new BaseResponse<string>("Card not found or not yours", HttpStatusCode.Forbidden);

            if (string.IsNullOrWhiteSpace(newPinCode) || !System.Text.RegularExpressions.Regex.IsMatch(newPinCode, @"^\d{4}$"))
                return new BaseResponse<string>("Pin code must be exactly 4 digits", HttpStatusCode.BadRequest);

            card.PinCode = PinHelper.HashPin(newPinCode);
            _cardRepository.Update(card);
            await _cardRepository.SaveChangeAsync();

            return new BaseResponse<string>("Pin code updated successfully",  HttpStatusCode.OK);
        }
    }

}
