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
        private readonly AzPayDbContext _context;
        private readonly IbanGenerator _ibanGenerator;

        public BankAccountService(AzPayDbContext context)
        {
            _context = context;
            _ibanGenerator = new IbanGenerator();
        }

        public async Task<BankAccount> CreateAsync(BankAccountCreateDto dto)
        {
            // GUID-dən 20 simvol çıxarırıq (unikaldır)
            string randomAccountNumber = Guid.NewGuid().ToString("N").Substring(0, 20);

            // IBAN yaradılır
            string iban = _ibanGenerator.GenerateIban(randomAccountNumber);

            var account = new BankAccount
            {
                UserId = dto.UserId,
                IBAN = iban,
                CreatedAt = DateTime.UtcNow,
                Balance = 0 // Yeni hesab üçün balans sıfırdır
            };

            _context.BankAccounts.Add(account);
            await _context.SaveChangesAsync();

            return account;
        }
        public async Task<bool> DeleteAsync(BankAccountDeleteDto dto)
        {
            var account = await _context.BankAccounts.FindAsync(dto.Id);
            if (account == null)
            {
                return false; // tapılmadı
            }

            _context.BankAccounts.Remove(account);
            await _context.SaveChangesAsync();

            return true; // uğurla silindi
        }
        public async Task<BaseResponse<List<BankAccountDto>>> GetAllAsync()
        {
            var accounts = await _context.BankAccounts
                .Select(b => new BankAccount
                {
                    Id = b.Id,
                    IBAN = b.IBAN,
                    UserId = b.UserId,
                    CreatedAt = b.CreatedAt,
                    Balance = b.Balance
                })
                .ToListAsync();

            if (accounts == null || !accounts.Any())
            {
                return new BaseResponse<List<BankAccountDto>>("No bank accounts found", false, HttpStatusCode.NotFound);
            }

            return new BaseResponse<List<BankAccountDto>>( accounts, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<BankAccountDto>> GetByIdAsync(Guid id)
        {
            var account = await _context.BankAccounts
                .Where(b => b.Id == id)
                .Select(b => new BankAccountDto
                {
                    Id = b.Id,
                    IBAN = b.IBAN,
                    UserId = b.UserId,
                    CreatedAt = b.CreatedAt,
                    Balance = b.Balance 
                })
                .FirstOrDefaultAsync();

            if (account == null)
            {
                return new BaseResponse<BankAccountDto>("Bank account not found", false, HttpStatusCode.NotFound);
            }

            return new BaseResponse<BankAccountDto>(account, "Bank account retrieved successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<IEnumerable<BankAccountDto>>> GetByUserIdAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new BaseResponse<IEnumerable<BankAccountDto>>("UserId is required", false, HttpStatusCode.BadRequest);

            var accounts = await _context.BankAccounts
                .Where(b => b.UserId == userId)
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
                return new BaseResponse<IEnumerable<BankAccountDto>>("No bank accounts found for this user", false, HttpStatusCode.NotFound);

            return new BaseResponse<IEnumerable<BankAccountDto>>(accounts, "Bank accounts retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<BaseResponse<string>> WithdrawAsync(string userId, BankAccountWithdrawDto dto)
        {
            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(b => b.Id == dto.BankAccountId && b.UserId == userId);

            if (account == null)
                return new BaseResponse<string>("Bank account not found", false, HttpStatusCode.NotFound);

            // 🔒 Frozen yoxlanışı
            var frozenCheck = CheckIfAccountFrozen(account);
            if (frozenCheck != null)
                return frozenCheck;

            if (dto.Amount <= 0)
                return new BaseResponse<string>("Withdrawal amount must be greater than zero", false, HttpStatusCode.BadRequest);

            if (account.Balance < dto.Amount)
                return new BaseResponse<string>("Insufficient funds", false, HttpStatusCode.BadRequest);

            account.Balance -= dto.Amount;
            await _context.SaveChangesAsync();

            return new BaseResponse<string>($"Withdrawal of {dto.Amount:C} successful", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string>> OrderCardAsync(BankAccountOrderCardDto dto, string userId)
        {
            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(x => x.Id == dto.BankAccountId && x.UserId == userId);

            if (account == null)
                return new BaseResponse<string>("Bank account not found or not yours", false, HttpStatusCode.Forbidden);

            // 🔒 Frozen yoxlanışı
            var frozenCheck = CheckIfAccountFrozen(account);
            if (frozenCheck != null)
                return frozenCheck;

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

            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            return new BaseResponse<string>(
                data: card.Id.ToString(),
                message: "Card order created. Waiting for approval",
                statusCode: HttpStatusCode.Created
            );
        }
        private string GenerateCVV()
        {
            var random = new Random();
            return random.Next(100, 999).ToString(); // 3 rəqəmli CVV
        }
        private BaseResponse<string>? CheckIfAccountFrozen(BankAccount account)
        {
            if (account.Status == BankAccountStatus.Frozen)
            {
                return new BaseResponse<string>(
                    "This bank account is frozen. Operation is not allowed.",
                    false,
                    HttpStatusCode.Forbidden
                );
            }

            return null; // frozen deyil, davam etmək olar
        }

        public async Task<BaseResponse<string>> ApproveCardAsync(BankAccountApproveCardDto dto)
        {
            var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == dto.CardId);

            if (card == null)
                return new BaseResponse<string>("Card not found", HttpStatusCode.NotFound);

            if (card.Status != CardStatus.Pending)
                return new BaseResponse<string>("Card is already processed", HttpStatusCode.BadRequest);

            card.Status = dto.Status;
            await _context.SaveChangesAsync();

            return new BaseResponse<string>("Card approved successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string>> FreezeBankAccountAsync(Guid accountId)
        {
            var account = await _context.BankAccounts.FirstOrDefaultAsync(a => a.Id == accountId);
            if (account == null)
                return new BaseResponse<string>("Bank account not found", HttpStatusCode.NotFound);

            if (account.Status == BankAccountStatus.Frozen)
                return new BaseResponse<string>("Account is already frozen", HttpStatusCode.BadRequest);

            account.Status = BankAccountStatus.Frozen;
            await _context.SaveChangesAsync();

            return new BaseResponse<string>("Bank account frozen successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<string>> UnfreezeBankAccountAsync(Guid accountId)
        {
            var account = await _context.BankAccounts.FirstOrDefaultAsync(a => a.Id == accountId);
            if (account == null)
                return new BaseResponse<string>("Bank account not found", HttpStatusCode.NotFound);

            if (account.Status == BankAccountStatus.Active)
                return new BaseResponse<string>("Account is already active", HttpStatusCode.BadRequest);

            account.Status = BankAccountStatus.Active;
            await _context.SaveChangesAsync();

            return new BaseResponse<string>("Bank account unfrozen successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<TransactionDto>>> ViewOwnTransactionAsync(string userId)
        {
            // istifadəçinin bank account-larını tap
            var accounts = await _context.BankAccounts
                .Where(a => a.UserId == userId)
                .Select(a => a.Id)
                .ToListAsync();

            if (!accounts.Any())
                return new BaseResponse<List<TransactionDto>>(new List<TransactionDto>(), "No accounts found", HttpStatusCode.NotFound);

            // əməliyyatları gətir
            var transactions = await _context.Transactions
                .Where(t => accounts.Contains((Guid)t.FromAccountId) || (t.ToAccountId != null && accounts.Contains(t.ToAccountId.Value)))
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Amount = t.Amount,
                    Type = t.Type, // TransactionType enum
                    CreatedAt = t.CreatedAt,
                    FromAccountId = (Guid)t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    Description = t.Description
                })
                .ToListAsync();

            return new BaseResponse<List<TransactionDto>>(transactions, "Transactions fetched successfully", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<BankAccountDto>>> GetMyBankAccountsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return new BaseResponse<List<BankAccountDto>>("UserId is required", false, HttpStatusCode.BadRequest);

            var accounts = await _context.BankAccounts
                .Where(b => b.UserId == userId)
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
                return new BaseResponse<List<BankAccountDto>>("No bank accounts found for this user", false, HttpStatusCode.NotFound);

            return new BaseResponse<List<BankAccountDto>>(accounts, "Bank accounts retrieved successfully", HttpStatusCode.OK);
        }

    }

}
