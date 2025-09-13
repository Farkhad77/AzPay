using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.TransactionDTOs;
using AzPay.Application.Shared;
using AzPay.Application.Shared.Helpers;
using AzPay.Domain.Entities;
using AzPay.Domain.Enums;
using AzPay.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly AzPayDbContext _context;
        private readonly IRepository<Transaction> _transactionRepository;
        private readonly IRepository<BankAccount> _bankAccountRepository;
        private readonly IRepository<Card> _cardRepository;
        private readonly IOtpService _otpService;
        private readonly IDatabase _redis;

        public TransactionService(AzPayDbContext context, IOtpService otpService, IConnectionMultiplexer redis,IRepository<Transaction> transactionRepository,
        IRepository<BankAccount> bankAccountRepository,
        IRepository<Card> cardRepository)
        {
            _context = context;
            _otpService = otpService;
            _redis = redis.GetDatabase();
            _transactionRepository = transactionRepository;
            _bankAccountRepository = bankAccountRepository;
            _cardRepository = cardRepository;
        }

        public async Task<BaseResponse<List<TransactionDto>>> GetAllAsync()
        {
            var transactions = await _transactionRepository
                .GetAllFiltered(
                    include: new Expression<Func<Transaction, object>>[]
                    {
                t => t.FromAccount,
                t => t.ToAccount,
                t => t.FromCard,
                t => t.ToCard
                    }
                )
                .ToListAsync();

            var dtoList = transactions.Select(t => new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type,
                FromAccountId = t.FromAccountId,
                ToAccountId = t.ToAccountId,
                FromCardId = t.FromCardId,
                ToCardId = t.ToCardId,
                CreatedAt = t.CreatedAt,
                Description = t.Description
            }).ToList();

            return new BaseResponse<List<TransactionDto>>("Transactions:", dtoList, HttpStatusCode.OK);
        }

        public async Task<BaseResponse<TransactionDto>> GetByIdAsync(Guid id)
        {
            var transaction = await _transactionRepository
                .GetByFiltered(
                    predicate: t => t.Id == id,
                    include: new Expression<Func<Transaction, object>>[]
                    {
                t => t.FromAccount,
                t => t.ToAccount,
                t => t.FromCard,
                t => t.ToCard
                    }
                )
                .FirstOrDefaultAsync();

            if (transaction == null)
                return new BaseResponse<TransactionDto>("Transaction not found", HttpStatusCode.NotFound);

            var dto = new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Type = transaction.Type,
                FromAccountId = transaction.FromAccountId,
                ToAccountId = transaction.ToAccountId,
                FromCardId = transaction.FromCardId,
                ToCardId = transaction.ToCardId,
                CreatedAt = transaction.CreatedAt,
                Description = transaction.Description
            };

            return new BaseResponse<TransactionDto>("Transaction:", dto, HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<TransactionDto>>> GetByCardIdAsync(Guid cardId)
        {
            var transactions = await _transactionRepository
                .GetByFiltered(
                    predicate: t => t.FromCardId == cardId || t.ToCardId == cardId,
                    include: new Expression<Func<Transaction, object>>[]
                    {
                    t => t.FromAccount,
                    t => t.ToAccount,
                    t => t.FromCard,
                    t => t.ToCard
                    }
                )
                .ToListAsync();

            if (!transactions.Any())
                return new BaseResponse<List<TransactionDto>>("No transactions found for this card", HttpStatusCode.NotFound);

            var dtoList = transactions.Select(t => new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type,
                FromAccountId = t.FromAccountId,
                ToAccountId = t.ToAccountId,
                FromCardId = t.FromCardId,
                ToCardId = t.ToCardId,
                CreatedAt = t.CreatedAt,
                Description = t.Description
            }).ToList();

            return new BaseResponse<List<TransactionDto>>("Transactions of this card:", dtoList, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<TransactionDto>>> GetMyTransactionsByCardIdAsync(Guid cardId, string userId)
        {
            var card = await _cardRepository
                .GetByFiltered(c => c.Id == cardId && c.UserId == userId)
                .FirstOrDefaultAsync();

            if (card == null)
                return new BaseResponse<List<TransactionDto>>("Card not found or not owned by the user", HttpStatusCode.Forbidden);

            var transactions = await _transactionRepository
                .GetByFiltered(
                    predicate: t => t.FromCardId == cardId || t.ToCardId == cardId,
                    include: new Expression<Func<Transaction, object>>[]
                    {
                    t => t.FromAccount,
                    t => t.ToAccount,
                    t => t.FromCard,
                    t => t.ToCard
                    }
                )
                .ToListAsync();

            if (!transactions.Any())
                return new BaseResponse<List<TransactionDto>>("No transactions found for this card", HttpStatusCode.NotFound);

            var dtoList = transactions.Select(t => new TransactionDto
            {
                Id = t.Id,
                Amount = t.Amount,
                Type = t.Type,
                FromAccountId = t.FromAccountId,
                ToAccountId = t.ToAccountId,
                FromCardId = t.FromCardId,
                ToCardId = t.ToCardId,
                CreatedAt = t.CreatedAt,
                Description = t.Description
            }).ToList();

            return new BaseResponse<List<TransactionDto>>("Transactions of this card:", dtoList, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<TransactionDto>>> GetByAccountIdAsync(Guid accountId)
        {
            var transactions = await _transactionRepository
                .GetByFiltered(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Amount = t.Amount,
                    Type = t.Type,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    FromCardId = t.FromCardId,
                    ToCardId = t.ToCardId,
                    CreatedAt = t.CreatedAt,
                    Description = t.Description
                })
                .ToListAsync();

            if (!transactions.Any())
                return new BaseResponse<List<TransactionDto>>("No transactions found for this account", HttpStatusCode.NotFound);

            return new BaseResponse<List<TransactionDto>>("Transactions of this Bank Account:", transactions, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<TransactionDto>>> GetMyTransactionsByAccountIdAsync(Guid accountId, string userId)
        {
            var account = await _bankAccountRepository
                .GetByFiltered(a => a.Id == accountId && a.UserId == userId)
                .FirstOrDefaultAsync();

            if (account == null)
                return new BaseResponse<List<TransactionDto>>("Account not found or not owned by the user", HttpStatusCode.Forbidden);

            var transactions = await _transactionRepository
                .GetByFiltered(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Amount = t.Amount,
                    Type = t.Type,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    FromCardId = t.FromCardId,
                    ToCardId = t.ToCardId,
                    CreatedAt = t.CreatedAt,
                    Description = t.Description
                })
                .ToListAsync();

            if (!transactions.Any())
                return new BaseResponse<List<TransactionDto>>("No transactions found for this account", HttpStatusCode.NotFound);

            return new BaseResponse<List<TransactionDto>>("Transactions of this Bank Account:", transactions, HttpStatusCode.OK);
        }

        public async Task<BaseResponse<List<TransactionDto>>> GetTransactionsByUserIdAsync(string userId)
        {
            var accountIds = await _bankAccountRepository
                .GetByFiltered(a => a.UserId == userId)
                .Select(a => a.Id)
                .ToListAsync();

            if (!accountIds.Any())
                return new BaseResponse<List<TransactionDto>>("User has no accounts", HttpStatusCode.NotFound);

            var transactions = await _transactionRepository
                .GetByFiltered(t =>
                    accountIds.Contains((Guid)t.FromAccountId) || accountIds.Contains((Guid)t.ToAccountId))
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    Amount = t.Amount,
                    Type = t.Type,
                    FromAccountId = t.FromAccountId,
                    ToAccountId = t.ToAccountId,
                    FromCardId = t.FromCardId,
                    ToCardId = t.ToCardId,
                    CreatedAt = t.CreatedAt,
                    Description = t.Description
                })
                .ToListAsync();

            if (!transactions.Any())
                return new BaseResponse<List<TransactionDto>>("No transactions found for this user", HttpStatusCode.NotFound);

            return new BaseResponse<List<TransactionDto>>("Transactions of User: ", transactions, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<TransactionDto>> TransferAccountToAccountAsync(TransactionBankAccountTransferDto dto, string userId)
        {
            // From account login user-a aid olmalıdır
            var fromAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(a => a.Id == dto.FromAccountId && a.UserId == userId);

            if (fromAccount == null)
                return new BaseResponse<TransactionDto>("FromAccount not found or not owned by user", HttpStatusCode.Forbidden);

            // 🔒 FromAccount status yoxlanışı
            var frozenCheck = CheckIfAccountFrozen(fromAccount);
            if (frozenCheck != null)
                return new BaseResponse<TransactionDto>(frozenCheck.Message, false, frozenCheck.StatusCode);

            // To account mövcud olmalıdır
            var toAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(a => a.Id == dto.ToAccountId);

            if (toAccount == null)
                return new BaseResponse<TransactionDto>("ToAccount not found", HttpStatusCode.NotFound);

            // 🔒 ToAccount status yoxlanışı
            frozenCheck = CheckIfAccountFrozen(toAccount);
            if (frozenCheck != null)
                return new BaseResponse<TransactionDto>(frozenCheck.Message, false, frozenCheck.StatusCode);

            // Balans yoxlaması
            if (fromAccount.Balance < dto.Amount)
                return new BaseResponse<TransactionDto>("Insufficient funds", HttpStatusCode.BadRequest);

            // Balansları yenilə
            fromAccount.Balance -= dto.Amount;
            toAccount.Balance += dto.Amount;

            // Transaction yarat
            var transaction = new Domain.Entities.Transaction
            {
                Amount = dto.Amount,
                Type = TransactionType.Transfer,
                FromAccountId = fromAccount.Id,
                ToAccountId = toAccount.Id,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            // DTO ilə cavab qaytar
            var transactionDto = new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Type = transaction.Type,
                FromAccountId = transaction.FromAccountId,
                ToAccountId = transaction.ToAccountId,
                CreatedAt = transaction.CreatedAt,
                Description = transaction.Description
            };

            return new BaseResponse<TransactionDto>("Transaction to bank account :", transactionDto, HttpStatusCode.Created);
        }

        public async Task<BaseResponse<string>> RequestCardToCardTransferAsync(string userId, string fromCardNumber, string toCardNumber, decimal amount)
        {
            var fromCard = await _context.Cards
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CardNumber == fromCardNumber && c.BankAccount.UserId == userId);

            if (fromCard == null)
                return new BaseResponse<string>("FromCard not found or not owned by user", HttpStatusCode.Forbidden);

            // 🔒 FromCard status check
            var blockedCheck = CheckIfCardBlocked<string>(fromCard);
            if (blockedCheck != null)
                return blockedCheck;

            if (amount <= 0 || amount > fromCard.BankAccount.Balance)
                return new BaseResponse<string>("Invalid amount", HttpStatusCode.BadRequest);

            var toCard = await _context.Cards
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CardNumber == toCardNumber);

            if (toCard == null)
                return new BaseResponse<string>("ToCard not found", HttpStatusCode.NotFound);

            // 🔒 ToCard status check
            blockedCheck = CheckIfCardBlocked<string>(toCard);
            if (blockedCheck != null)
                return blockedCheck;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || string.IsNullOrEmpty(user.Email))
                return new BaseResponse<string>("User email not found", HttpStatusCode.NotFound);

            // Redis-də saxlanacaq pending transfer
            var transferData = new TransferRequestDto
            {
                FromCardNumber = fromCardNumber,
                ToCardNumber = toCardNumber,
                Amount = amount,
                UserId = userId
            };

            string transferJson = JsonSerializer.Serialize(transferData);
            await _redis.StringSetAsync($"transfer:{userId}", transferJson, TimeSpan.FromSeconds(30));

            // OTP göndər
            await _otpService.GenerateOtpByUserIdAsync(userId);

            return new BaseResponse<string>("OTP sent to your registered email, confirm within 30 seconds", HttpStatusCode.OK);
        }



        // 🔹 Step 2: OTP təsdiqi → Əməliyyatı icra et
        public async Task<BaseResponse<string>> ConfirmCardToCardTransferAsync(string userId, string otp)
        {
            // OTP check (userId ilə)
            var isValidOtp = await _otpService.VerifyOtpByUserIdAsync(userId, otp);
            if (!isValidOtp)
                return new BaseResponse<string>("Invalid or expired OTP", HttpStatusCode.BadRequest);

            // əməliyyatı Redis-dən götür
            var transferJson = await _redis.StringGetAsync($"transfer:{userId}");
            if (transferJson.IsNullOrEmpty)
                return new BaseResponse<string>("No pending transfer found", HttpStatusCode.NotFound);

            var transferData = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(transferJson!);

            string fromCardNumber = transferData.GetProperty("FromCardNumber").GetString()!;
            string toCardNumber = transferData.GetProperty("ToCardNumber").GetString()!;
            decimal amount = transferData.GetProperty("Amount").GetDecimal();

            var fromCard = await _context.Cards.Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CardNumber == fromCardNumber);
            var toCard = await _context.Cards.Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CardNumber == toCardNumber);

            if (fromCard == null || toCard == null)
                return new BaseResponse<string>("Cards not found", HttpStatusCode.NotFound);

            // balans dəyiş
            fromCard.BankAccount.Balance -= amount;
            toCard.BankAccount.Balance += amount;

            // transaction yaz
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = amount,
                Type = TransactionType.Transfer,
                FromAccountId = fromCard.BankAccountId,
                ToAccountId = toCard.BankAccountId,
                CreatedAt = DateTime.UtcNow,
                Description = "Card-to-card transfer with OTP"
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            // Redis-dən sil
            await _redis.KeyDeleteAsync($"transfer:{userId}");

            return new BaseResponse<string>("Transfer successful", HttpStatusCode.OK);
        }
        public async Task<BaseResponse<TransactionDto>> CardWithdrawAsync(TransactionCardWithdrawDto dto, string userId)
        {
            var card = await _context.Cards
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CardNumber == dto.CardNumber && c.BankAccount.UserId == userId);

            if (card == null)
                return new BaseResponse<TransactionDto>("Card not found or not owned by user", HttpStatusCode.Forbidden);

            // 🔒 Card status yoxlanışı
            var blockedCheck = CheckIfCardBlocked<TransactionDto>(card);
            if (blockedCheck != null)
                return blockedCheck;

            var account = card.BankAccount;

            // 🔐 PIN yoxlama
            if (string.IsNullOrWhiteSpace(dto.PinCode))
                return new BaseResponse<TransactionDto>("Pin code is required", HttpStatusCode.BadRequest);

            if (!PinHelper.VerifyPin(dto.PinCode, card.PinCode))
                return new BaseResponse<TransactionDto>("Invalid pin code", HttpStatusCode.Forbidden);

            if (dto.Amount <= 0)
                return new BaseResponse<TransactionDto>("Amount must be greater than zero", HttpStatusCode.BadRequest);

            if (account.Balance < dto.Amount)
                return new BaseResponse<TransactionDto>("Insufficient balance", HttpStatusCode.BadRequest);

            // Balansı azaldırıq
            account.Balance -= dto.Amount;

            // Transaction yaradırıq
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = dto.Amount,
                Type = TransactionType.Withdraw,
                CreatedAt = DateTime.UtcNow,
                FromAccountId = account.Id,
                Description = $"Withdraw from card {card.CardNumber}"
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            var result = new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Type = transaction.Type,
                CreatedAt = transaction.CreatedAt,
                FromAccountId = transaction.FromAccountId,
                ToAccountId = transaction.ToAccountId,
                Description = transaction.Description
            };

            return new BaseResponse<TransactionDto>("Withdraw successful", result, HttpStatusCode.Created);
        }

        public async Task<BaseResponse<TransactionDto>> DepositToBankAccountAsync(TransactionDepositBankAccountDto dto, string userId)
        {
            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(a => a.Id == dto.BankAccountId && a.UserId == userId);

            if (account == null)
                return new BaseResponse<TransactionDto>("Bank account not found or not owned by user", HttpStatusCode.Forbidden);

            // 🔒 Frozen yoxlanışı
            var frozenCheck = CheckIfAccountFrozen(account);
            if (frozenCheck != null)
                return new BaseResponse<TransactionDto>(frozenCheck.Message, false, frozenCheck.StatusCode);

            if (dto.Amount <= 0)
                return new BaseResponse<TransactionDto>("Amount must be greater than zero", HttpStatusCode.BadRequest);

            account.Balance += dto.Amount;

            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = dto.Amount,
                Type = TransactionType.Deposit,
                CreatedAt = DateTime.UtcNow,
                ToAccountId = account.Id,
                Description = $"Deposit to bank account {account.IBAN}"
            };

            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            var result = new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Type = transaction.Type,
                CreatedAt = transaction.CreatedAt,
                FromAccountId = transaction.FromAccountId,
                ToAccountId = transaction.ToAccountId,
                Description = transaction.Description
            };

            return new BaseResponse<TransactionDto>("Deposit successful", result, HttpStatusCode.Created);
        }
        // Card Deposit
        public async Task<BaseResponse<TransactionDto>> DepositToCardAsync(TransactionDepositCardDto dto, string userId)
        {
            // Card-ı gətiririk və istifadəçinin sahibi olduğunu yoxlayırıq
            var card = await _context.Cards
                .FirstOrDefaultAsync(c => c.CardNumber == dto.CardNumber && c.BankAccount.UserId == userId);

            if (card == null)
                return new BaseResponse<TransactionDto>("Card not found or not owned by user", HttpStatusCode.Forbidden);

            // 🔐 PIN yoxlama
            if (string.IsNullOrWhiteSpace(dto.PinCode))
                return new BaseResponse<TransactionDto>("Pin code is required", HttpStatusCode.BadRequest);

            if (!PinHelper.VerifyPin(dto.PinCode, card.PinCode))
                return new BaseResponse<TransactionDto>("Invalid pin code", HttpStatusCode.Forbidden);

            // Düzgün məbləği yoxlayırıq
            if (dto.Amount <= 0)
                return new BaseResponse<TransactionDto>("Amount must be greater than zero", HttpStatusCode.BadRequest);

            // Card balansını artırırıq
            card.Balance += dto.Amount;

            // Transaction yaratmaq
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = dto.Amount,
                Type = TransactionType.Deposit,
                CreatedAt = DateTime.UtcNow,
                ToCardId = card.Id,  // Card yönümlü transaction
                Description = $"Deposit via card {card.CardNumber}"
            };

            // Transaction DB-yə əlavə olunur
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            // DTO yaradılır
            var result = new TransactionDto
            {
                Id = transaction.Id,
                Amount = transaction.Amount,
                Type = transaction.Type,
                CreatedAt = transaction.CreatedAt,
                ToCardId = transaction.ToCardId,
                Description = transaction.Description
            };

            return new BaseResponse<TransactionDto>("Deposit successful", result, HttpStatusCode.Created);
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
        private BaseResponse<T>? CheckIfCardBlocked<T>(Card card)
        {
            if (card.Status == CardStatus.Blocked)
            {
                return new BaseResponse<T>(
                    "This card is blocked. Operation is not allowed.",
                    false,
                    HttpStatusCode.Forbidden
                );
            }

            return null; // blocked deyil, davam etmək olar
        }
    }
}
