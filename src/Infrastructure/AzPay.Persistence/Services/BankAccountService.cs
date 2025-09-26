using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.BankAccountDTOs;
using AzPay.Application.DTOs.TransactionDTOs;
using AzPay.Application.Shared;
using AzPay.Application.Shared.Helpers;
using AzPay.Domain.Entities;
using AzPay.Domain.Enums;
using AzPay.Persistence.Contexts;
using AzPay.Persistence.Migrations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using CardStatus = AzPay.Domain.Enums.CardStatus;

namespace AzPay.Persistence.Services
{
    public class BankAccountService : IBankAccountService
    {
        private readonly IRepository<BankAccount> _bankAccountRepository;
        private readonly IRepository<Domain.Entities.Transaction> _transactionRepository;
        private readonly IRepository<Card> _cardRepository;
        private readonly IbanGenerator _ibanGenerator;

        public BankAccountService(
            IRepository<BankAccount> bankAccountRepository,
            IRepository<Domain.Entities.Transaction> transactionRepository,
            IRepository<Card> cardRepository
        )
        {
            _bankAccountRepository = bankAccountRepository;
            _transactionRepository = transactionRepository;
            _cardRepository = cardRepository;
            _ibanGenerator = new IbanGenerator();
        }

        public async Task<BaseResponse<BankAccountDto>> CreateAsync(BankAccountCreateDto dto)
        {
            string randomAccountNumber = Guid.NewGuid().ToString("N").Substring(0, 20);
            string iban = _ibanGenerator.GenerateIban(randomAccountNumber);

            var account = new BankAccount
            {
                UserId = dto.UserId,
                IBAN = iban,
                CreatedAt = DateTime.UtcNow,
                Balance = 0,
                Status = BankAccountStatus.Active
            };

            await _bankAccountRepository.AddAsync(account);
            await _bankAccountRepository.SaveChangeAsync();

            var accountDto = new BankAccountDto
            {
                Id = account.Id,
                IBAN = account.IBAN,
                UserId = account.UserId,
                CreatedAt = account.CreatedAt,
                Balance = account.Balance
            };

            return new BaseResponse<BankAccountDto>(accountDto, "Bank account created successfully", HttpStatusCode.Created);
        }

        public async Task<BaseResponse<bool>> DeleteAsync(BankAccountDeleteDto dto)
        {
            var account = await _bankAccountRepository.GetByIdAsync(dto.Id);
            if (account == null)
                return new BaseResponse<bool>("Bank account not found", HttpStatusCode.NotFound);

            _bankAccountRepository.Delete(account);
            await _bankAccountRepository.SaveChangeAsync();

            return new BaseResponse<bool>(true, "Bank account deleted successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<PagedResponse<BankAccountDto>>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _bankAccountRepository.GetAll();

            var totalRecords = await query.CountAsync();

            var accounts = await query
                .OrderBy(b => b.CreatedAt) // sıralama (optional)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BankAccountDto
                {
                    Id = b.Id,
                    IBAN = b.IBAN,
                    UserId = b.UserId,
                    CreatedAt = b.CreatedAt,
                    Balance = b.Balance
                }).ToListAsync();

            if (!accounts.Any())
                return new BaseResponse<PagedResponse<BankAccountDto>>("No bank accounts found", HttpStatusCode.NotFound);

            var pagedResponse = new PagedResponse<BankAccountDto>(accounts, totalRecords, pageNumber, pageSize);

            return new BaseResponse<PagedResponse<BankAccountDto>>(pagedResponse, "Bank accounts retrieved successfully", HttpStatusCode.OK);
        }


        public async Task<BaseResponse<BankAccountDto>> GetByIdAsync(Guid id)
        {
            var account = await _bankAccountRepository.GetByFiltered(b => b.Id == id)
                .Select(b => new BankAccountDto
                {
                    Id = b.Id,
                    IBAN = b.IBAN,
                    UserId = b.UserId,
                    CreatedAt = b.CreatedAt,
                    Balance = b.Balance
                }).FirstOrDefaultAsync();

            if (account == null)
                return new BaseResponse<BankAccountDto>("Bank account not found", HttpStatusCode.NotFound);

            return new BaseResponse<BankAccountDto>(account, "Bank account retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<BankAccountDto>>> GetByUserIdAsync(string userId)
        {
            var accounts = await _bankAccountRepository.GetByFiltered(b => b.UserId == userId)
                .Select(b => new BankAccountDto
                {
                    Id = b.Id,
                    IBAN = b.IBAN,
                    UserId = b.UserId,
                    CreatedAt = b.CreatedAt,
                    Balance = b.Balance
                }).ToListAsync();

            if (!accounts.Any())
                return new BaseResponse<List<BankAccountDto>>("No bank accounts found for this user", HttpStatusCode.NotFound);

            return new BaseResponse<List<BankAccountDto>>(accounts, "Bank accounts retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> WithdrawAsync(string userId, BankAccountWithdrawDto dto)
        {
            var account = await _bankAccountRepository.GetByFiltered(b => b.Id == dto.BankAccountId && b.UserId == userId)
                .FirstOrDefaultAsync();

            if (account == null)
                return new BaseResponse<string>("Bank account not found", HttpStatusCode.NotFound);

            if (account.Status == BankAccountStatus.Frozen)
                return new BaseResponse<string>("This bank account is frozen.", HttpStatusCode.Forbidden);

            if (dto.Amount <= 0)
                return new BaseResponse<string>("Withdrawal amount must be greater than zero", HttpStatusCode.BadRequest);

            if (account.Balance < dto.Amount)
                return new BaseResponse<string>("Insufficient funds", HttpStatusCode.BadRequest);

            account.Balance -= dto.Amount;
            _bankAccountRepository.Update(account);
            await _bankAccountRepository.SaveChangeAsync();

            
            var transaction = new Domain.Entities.Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Amount = dto.Amount,
                Type = Domain.Enums.TransactionType.Withdraw,
                FromAccountId = account.Id,
                CreatedAt = DateTime.UtcNow
            };

            await _transactionRepository.AddAsync(transaction);
            await _transactionRepository.SaveChangeAsync();

            return new BaseResponse<string>("Withdrawal successful", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> OrderCardAsync(BankAccountOrderCardDto dto, string userId)
        {
            var account = await _bankAccountRepository.GetByFiltered(b => b.Id == dto.BankAccountId && b.UserId == userId)
                .FirstOrDefaultAsync();

            if (account == null)
                return new BaseResponse<string>("Bank account not found or not yours", HttpStatusCode.Forbidden);

            if (account.Status == BankAccountStatus.Frozen)
                return new BaseResponse<string>("This bank account is frozen.", HttpStatusCode.Forbidden);

            string cardNumber = CardNumberGenerator.GenerateVisaCardNumber();

            var card = new Card
            {
                Id = Guid.NewGuid(),
                CardNumber = cardNumber,
                CVV = GenerateCVV(),
                BankAccountId = account.Id,
                Status = CardStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UserId = userId,
                PinCode = PinHelper.HashPin(dto.PinCode)
            };

            await _cardRepository.AddAsync(card);
            await _cardRepository.SaveChangeAsync();

            return new BaseResponse<string>( "Card order created. Waiting for approval",  HttpStatusCode.Created);
        }

        public async Task<BaseResponse<string>> ApproveCardAsync(BankAccountApproveCardDto dto)
        {
            var card = await _cardRepository.GetByIdAsync(dto.CardId);

            if (card == null)
                return new BaseResponse<string>("Card not found", HttpStatusCode.NotFound);

            if (card.Status != CardStatus.Pending)
                return new BaseResponse<string>("Card is already processed", HttpStatusCode.BadRequest);

            card.Status = dto.Status;
            _cardRepository.Update(card);
            await _cardRepository.SaveChangeAsync();

            return new BaseResponse<string>("Card approved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> FreezeBankAccountAsync(Guid accountId)
        {
            var account = await _bankAccountRepository.GetByIdAsync(accountId);
            if (account == null)
                return new BaseResponse<string>("Bank account not found", HttpStatusCode.NotFound);

            if (account.Status == BankAccountStatus.Frozen)
                return new BaseResponse<string>("Account is already frozen", HttpStatusCode.BadRequest);

            account.Status = BankAccountStatus.Frozen;
            _bankAccountRepository.Update(account);
            await _bankAccountRepository.SaveChangeAsync();

            return new BaseResponse<string>("Bank account frozen successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> UnfreezeBankAccountAsync(Guid accountId)
        {
            var account = await _bankAccountRepository.GetByIdAsync(accountId);
            if (account == null)
                return new BaseResponse<string>("Bank account not found", HttpStatusCode.NotFound);

            if (account.Status == BankAccountStatus.Active)
                return new BaseResponse<string>("Account is already active", HttpStatusCode.BadRequest);

            account.Status = BankAccountStatus.Active;
            _bankAccountRepository.Update(account);
            await _bankAccountRepository.SaveChangeAsync();

            return new BaseResponse<string>("Bank account unfrozen successfully",  HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<TransactionDto>>> ViewOwnTransactionAsync(string userId)
        {
            var accountIds = await _bankAccountRepository.GetByFiltered(a => a.UserId == userId)
                .Select(a => a.Id).ToListAsync();

            if (!accountIds.Any())
                return new BaseResponse<List<TransactionDto>>(new List<TransactionDto>(), "No accounts found", HttpStatusCode.NotFound);

            var transactions = await _transactionRepository.GetByFiltered(t =>
                accountIds.Contains((Guid)t.FromAccountId) ||
                (t.ToAccountId != null && accountIds.Contains(t.ToAccountId.Value)))
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Amount = t.Amount,
                    Type = t.Type,
                    CreatedAt = t.CreatedAt,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    Description = t.Description
                }).ToListAsync();

            return new BaseResponse<List<TransactionDto>>(transactions, "Transactions fetched successfully", HttpStatusCode.OK);
        }
      
      
        public async Task<BaseResponse<List<BankAccountDto>>> GetMyBankAccountsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new BaseResponse<List<BankAccountDto>>("UserId is required", HttpStatusCode.BadRequest);

            var accounts = await _bankAccountRepository.GetByFiltered(b => b.UserId == userId)
                .Select(b => new BankAccountDto
                {
                    Id = b.Id,
                    IBAN = b.IBAN,
                    UserId = b.UserId,
                    CreatedAt = b.CreatedAt,
                    Balance = b.Balance
                })
                .ToListAsync();

            if (!accounts.Any())
                return new BaseResponse<List<BankAccountDto>>("No bank accounts found for this user", HttpStatusCode.NotFound);

            return new BaseResponse<List<BankAccountDto>>(accounts, "Bank accounts retrieved successfully", HttpStatusCode.OK);
        }


        private string GenerateCVV()
        {
            var random = new Random();
            return random.Next(100, 999).ToString();
        }
    }



}
