using AzPay.Application.Abstracts.Repositories;
using AzPay.Application.Abstracts.Services;
using AzPay.Application.DTOs.DepositAccountDTOs;
using AzPay.Application.Shared;
using AzPay.Domain.Entities;
using AzPay.Domain.Enums;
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
    public class DepositService : IDepositService
    {
        private readonly IRepository<DepositAccount> _depositRepository;
        private readonly IRepository<BankAccount> _bankAccountRepository;
        private readonly IRepository<Transaction> _transactionRepository;


        public DepositService(IRepository<DepositAccount> depositRepository, IRepository<BankAccount> bankAccountRepository, IRepository<Transaction> transactionRepository)
        {
            _depositRepository = depositRepository;
            _bankAccountRepository = bankAccountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<BaseResponse<DepositAccount>> CreateDepositAsync(CreateDepositDto dto, string userId)
        {
            // 1️⃣ IBAN user-ə aid olduğunu yoxla
            var bankAccount = await _bankAccountRepository.GetByFiltered(
                b => b.UserId == userId && b.IBAN == dto.IBAN
            ).FirstOrDefaultAsync();

            if (bankAccount == null)
                return new BaseResponse<DepositAccount>("Yanlış IBAN və ya istifadəçiyə aid deyil", HttpStatusCode.BadRequest);

            // 2️⃣ Pul çıxışı (balance yoxlama)
            if (bankAccount.Balance < dto.Amount)
                return new BaseResponse<DepositAccount>("Bank hesabında kifayət qədər pul yoxdur", HttpStatusCode.BadRequest);

            bankAccount.Balance -= dto.Amount;
            _bankAccountRepository.Update(bankAccount);

            // 3️⃣ Term-ə görə faiz
            decimal interestRate = dto.Term switch
            {
                DepositTerm.ThreeMonths => 3m,
                DepositTerm.SixMonths => 5m,
                DepositTerm.TwelveMonths => 7m,
                DepositTerm.EighteenMonths => 8m,
                DepositTerm.TwentyFourMonths => 10m,
                _ => throw new ArgumentException("Yanlış term seçimi")
            };

            // 4️⃣ Deposit yarat
            var deposit = new DepositAccount
            {
                UserId = userId,
                Principal = dto.Amount,
                Term = dto.Term,
                InterestRate = interestRate,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths((int)dto.Term)
            };

            await _depositRepository.AddAsync(deposit);
            await _depositRepository.SaveChangeAsync();
            await _bankAccountRepository.SaveChangeAsync();

            // 5️⃣ Transaction log
            await _transactionRepository.AddAsync(new Transaction
            {
                UserId = userId,
                Amount = dto.Amount,
                Type = TransactionType.Deposit,
                CreatedAt = DateTime.UtcNow
            });
            await _transactionRepository.SaveChangeAsync();

            return new BaseResponse<DepositAccount>(deposit, "Deposit yaradıldı və pul IBAN-dan köçürüldü", HttpStatusCode.Created);
        }

    }

}
