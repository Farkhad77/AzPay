using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.TransactionDTOs;
using AzPay.Application.Shared;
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
    public class TransactionService : ITransactionService
    {
        private readonly AzPayDbContext _context;

        public TransactionService(AzPayDbContext context)
        {
            _context = context;
        }

        public async Task<BaseResponse<List<TransactionDto>>> GetAllAsync()
        {
            var transactions = await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Include(t => t.FromCard)
                .Include(t => t.ToCard)
                .ToListAsync();

            var transactionDtos = transactions.Select(t => new TransactionDto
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

            return new BaseResponse<List<TransactionDto>>("Transactions:",transactionDtos, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<TransactionDto>> GetByIdAsync(Guid id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Include(t => t.FromCard)
                .Include(t => t.ToCard)
                .FirstOrDefaultAsync(t => t.Id == id);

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
            var transactions = await _context.Transactions
                .Where(t => t.FromCardId == cardId || t.ToCardId == cardId)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Include(t => t.FromCard)
                .Include(t => t.ToCard)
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
            // Əvvəl kartı yoxlayaq - bu userə məxsusdurmu?
            var card = await _context.Cards.FirstOrDefaultAsync(c => c.Id == cardId && c.UserId == userId);

            if (card == null)
                return new BaseResponse<List<TransactionDto>>("Card not found or not owned by the user", HttpStatusCode.Forbidden);

            var transactions = await _context.Transactions
                .Where(t => t.FromCardId == cardId || t.ToCardId == cardId)
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Include(t => t.FromCard)
                .Include(t => t.ToCard)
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
            var transactions = await _context.Transactions
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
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
            // Accountun bu user-a aid olub olmadığını yoxla
            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.UserId == userId);

            if (account == null)
                return new BaseResponse<List<TransactionDto>>(
                    "Account not found or not owned by the user",
                    HttpStatusCode.Forbidden
                );

            // Transaction-ları seç
            var transactions = await _context.Transactions
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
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
                return new BaseResponse<List<TransactionDto>>(
                    "No transactions found for this account",
                    HttpStatusCode.NotFound
                );

            return new BaseResponse<List<TransactionDto>>("Transactions of this Bank Account:", transactions, HttpStatusCode.OK);
        }
        public async Task<BaseResponse<List<TransactionDto>>> GetTransactionsByUserIdAsync(string userId)
        {
            // User-a aid olan account-ları tap
            var accountIds = await _context.BankAccounts
                .Where(a => a.UserId == userId)
                .Select(a => a.Id)
                .ToListAsync();

            if (!accountIds.Any())
                return new BaseResponse<List<TransactionDto>>("User has no accounts", HttpStatusCode.NotFound);

            // Bu account-lara aid transaction-ları al
            var transactions = await _context.Transactions
                .Where(t => accountIds.Contains((Guid)t.FromAccountId) || accountIds.Contains((Guid)t.ToAccountId))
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

            // To account mövcud olmalıdır
            var toAccount = await _context.BankAccounts
                .FirstOrDefaultAsync(a => a.Id == dto.ToAccountId);

            if (toAccount == null)
                return new BaseResponse<TransactionDto>("ToAccount not found", HttpStatusCode.NotFound);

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

        // --- Carddan Carda Transfer ---
        public async Task<BaseResponse<TransactionDto>> TransferCardToCardAsync(TransactionCardTransferDto dto, string userId)
        {
            // From card login user-a aid olmalıdır
            var fromCard = await _context.Cards
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.Id == dto.FromCardId && c.UserId == userId);

            if (fromCard == null)
                return new BaseResponse<TransactionDto>("FromCard not found or not owned by user", HttpStatusCode.Forbidden);

            // To card mövcud olmalıdır
            var toCard = await _context.Cards
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.Id == dto.ToCardId);

            if (toCard == null)
                return new BaseResponse<TransactionDto>("ToCard not found", HttpStatusCode.NotFound);

            // Balans yoxlaması
            if (fromCard.BankAccount.Balance < dto.Amount)
                return new BaseResponse<TransactionDto>("Insufficient funds", HttpStatusCode.BadRequest);

            // Balansları yenilə
            fromCard.BankAccount.Balance -= dto.Amount;
            toCard.BankAccount.Balance += dto.Amount;

            // Transaction yarat
            var transaction = new Domain.Entities.Transaction
            {
                Amount = dto.Amount,
                Type = TransactionType.Transfer,
                FromCardId = fromCard.Id,
                ToCardId = toCard.Id,
                FromAccountId = fromCard.BankAccountId,
                ToAccountId = toCard.BankAccountId,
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
                FromCardId = transaction.FromCardId,
                ToCardId = transaction.ToCardId,
                CreatedAt = transaction.CreatedAt,
                Description = transaction.Description
            };

            return new BaseResponse<TransactionDto>("Transaction to card :",transactionDto, HttpStatusCode.Created);
        }
        public async Task<BaseResponse<TransactionDto>> CardWithdrawAsync(TransactionCardWithdrawDto dto, string userId)
        {
            // kartı userə məxsus olub olmadığını yoxla
            var card = await _context.Cards
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CardNumber == dto.CardNumber && c.BankAccount.UserId == userId);

            if (card == null)
                return new BaseResponse<TransactionDto>("Card not found or not owned by user", HttpStatusCode.Forbidden);

            var account = card.BankAccount;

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

            // Manual DTO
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

            return new BaseResponse<TransactionDto>("Withdraw:",result, HttpStatusCode.Created);
        }
        public async Task<BaseResponse<TransactionDto>> DepositToBankAccountAsync(TransactionDepositBankAccountDto dto, string userId)
        {
            var account = await _context.BankAccounts
                .FirstOrDefaultAsync(a => a.Id == dto.BankAccountId && a.UserId == userId);

            if (account == null)
                return new BaseResponse<TransactionDto>("Bank account not found or not owned by user", HttpStatusCode.Forbidden);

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

            return new BaseResponse<TransactionDto>("Deposit: ",result, HttpStatusCode.Created);
        }

        // Card Deposit
        public async Task<BaseResponse<TransactionDto>> DepositToCardAsync(TransactionDepositCardDto dto, string userId)
        {
            var card = await _context.Cards
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CardNumber == dto.CardNumber && c.BankAccount.UserId == userId);

            if (card == null)
                return new BaseResponse<TransactionDto>("Card not found or not owned by user", HttpStatusCode.Forbidden);

            var account = card.BankAccount;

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
                Description = $"Deposit via card {card.CardNumber}"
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

            return new BaseResponse<TransactionDto>("Deposit: ",result, HttpStatusCode.Created);
        }


    }
}
