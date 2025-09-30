using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.CardDTOs;
using AzPay.Application.DTOs.TransactionDTOs;
using AzPay.Application.Shared;
using AzPay.Application.Shared.Helpers;
using AzPay.Domain.Entities;
using AzPay.Domain.Enums;
using AzPay.Persistence.Contexts;
using AzPay.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class CardService : ICardService
    {
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<Transaction> _transactionRepository;

        public CardService(IRepository<Card> cardRepository, IRepository<Transaction> transactionRepository)
        {
            _cardRepository = cardRepository;
            _transactionRepository = transactionRepository;
        }
        public async Task<BaseResponse<List<TransactionDto>>> GetMyCardTransactionsAsync(Guid cardId, string userId)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);

            if (card == null)
                return new BaseResponse<List<TransactionDto>>("Card not found", HttpStatusCode.NotFound);

            if (card.UserId != userId)
                return new BaseResponse<List<TransactionDto>>("You are not authorized to view transactions for this card", HttpStatusCode.Forbidden);

            // Transactionları çəkirik (repository-nin sənə uyğun implementasiyasına görə dəyişə bilər)
            var transactions = await _transactionRepository.GetByFiltered(
                t => t.FromCardId == cardId || t.ToCardId == cardId,
                include: new Expression<Func<Transaction, object>>[]
                {
            t => t.FromCard,
            t => t.ToCard
                }
            ).Select(t => new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                CreatedAt = t.CreatedAt,
                FromCardId = t.FromCardId,
                ToCardId = t.ToCardId,
                FromAccountId = t.FromAccountId,
                ToAccountId = t.ToAccountId,
              
            }).ToListAsync();

            if (!transactions.Any())
                return new BaseResponse<List<TransactionDto>>("No transactions found for this card", HttpStatusCode.NotFound);

            return new BaseResponse<List<TransactionDto>>(transactions, "Card transactions retrieved successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<PagedResponse<TransactionDto>>> GetCardTransactionsForAdminAsync(
        Guid cardId,
        int pageNumber = 1,
        int pageSize = 10)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);

            if (card == null)
                return new BaseResponse<PagedResponse<TransactionDto>>("Card not found", HttpStatusCode.NotFound);

            var query = _transactionRepository.GetByFiltered(
                t => t.FromCardId == cardId || t.ToCardId == cardId,
                include: new Expression<Func<Transaction, object>>[]
                {
            t => t.FromCard,
            t => t.ToCard
                }
            );

            var totalRecords = await query.CountAsync();

            var transactions = await query
                .OrderByDescending(t => t.CreatedAt) // ən yenilər birinci gəlsin
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Amount = t.Amount,
                    CreatedAt = t.CreatedAt,
                    FromCardId = t.FromCardId,
                    ToCardId = t.ToCardId,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                   
                })
                .ToListAsync();

            if (!transactions.Any())
                return new BaseResponse<PagedResponse<TransactionDto>>("No transactions found for this card", HttpStatusCode.NotFound);

            var pagedResponse = new PagedResponse<TransactionDto>(transactions, totalRecords, pageNumber, pageSize);

            return new BaseResponse<PagedResponse<TransactionDto>>(pagedResponse, "Card transactions retrieved successfully", HttpStatusCode.OK);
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
