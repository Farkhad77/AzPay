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

        public async Task<BaseResponse<DepositAccount>> CreateDepositAsync(DepositAccountCreateDto dto, string userId)
        {
            
            var bankAccount = await _bankAccountRepository.GetByFiltered(
                b => b.UserId == userId && b.IBAN == dto.IBAN
            ).FirstOrDefaultAsync();

            if (bankAccount == null)
                return new BaseResponse<DepositAccount>("Yanlış IBAN və ya istifadəçiyə aid deyil", HttpStatusCode.BadRequest);

            
            if (bankAccount.Balance < dto.Amount)
                return new BaseResponse<DepositAccount>("Bank hesabında kifayət qədər pul yoxdur", HttpStatusCode.BadRequest);

            bankAccount.Balance -= dto.Amount;
            _bankAccountRepository.Update(bankAccount);

            
            decimal annualInterestRate = 0.10m;

          
            int months = (int)dto.Term;
            decimal interest = dto.Amount * annualInterestRate / 12 * months;

            
            var deposit = new DepositAccount
            {
                UserId = userId,
                Principal = dto.Amount,
                Term = dto.Term,
                InterestRate = annualInterestRate * 100, 
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(months),
               
            };

            await _depositRepository.AddAsync(deposit);
            await _depositRepository.SaveChangeAsync();
            await _bankAccountRepository.SaveChangeAsync();

            
            await _transactionRepository.AddAsync(new Transaction
            {
                UserId = userId,
                Amount = dto.Amount,
                Type = TransactionType.Deposit,
                CreatedAt = DateTime.UtcNow
            });
            await _transactionRepository.SaveChangeAsync();

            return new BaseResponse<DepositAccount>(deposit, $"Deposit yaradıldı.  AZN", HttpStatusCode.Created);
        }
        public async Task<BaseResponse<decimal>> WithdrawDepositAsync(Guid depositaccountId, string userId)
        {
            var deposit = await _depositRepository.GetByFiltered(
                d => d.Id == depositaccountId && d.UserId == userId
            ).FirstOrDefaultAsync();

            if (deposit == null)
                return new BaseResponse<decimal>("Deposit tapılmadı və ya istifadəçiyə aid deyil", HttpStatusCode.NotFound);

            
            var bankAccount = await _bankAccountRepository.GetByFiltered(
                b => b.UserId == userId
            ).FirstOrDefaultAsync();

            if (bankAccount == null)
                return new BaseResponse<decimal>("Bank hesabı tapılmadı", HttpStatusCode.NotFound);

            decimal payoutAmount;

            if (DateTime.UtcNow < deposit.EndDate)
            {
                
                decimal penalty = deposit.Principal * 0.01m;
                payoutAmount = deposit.Principal - penalty;
            }
            else
            {
                
                payoutAmount = deposit.Principal + deposit.ExpectedInterest;
            }

            
            bankAccount.Balance += payoutAmount;
            _bankAccountRepository.Update(bankAccount);

            
            deposit.IsClosed = true;
            _depositRepository.Update(deposit);

            
            await _transactionRepository.AddAsync(new Transaction
            {
                UserId = userId,
                Amount = payoutAmount,
                Type = TransactionType.Withdraw,
                CreatedAt = DateTime.UtcNow
            });

            await _depositRepository.SaveChangeAsync();
            await _bankAccountRepository.SaveChangeAsync();
            await _transactionRepository.SaveChangeAsync();

            return new BaseResponse<decimal>( "Deposit bağlandı, vəsait geri ödəndi", payoutAmount,HttpStatusCode.OK);
        }
        public async Task<BaseResponse<PagedResponse<DepositAccount>>> GetAllDepositsAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _depositRepository.GetAll();

            var totalRecords = await query.CountAsync();

            var deposits = await query
                .OrderByDescending(d => d.CreatedAt) // ən son açılan depozitləri önə gətir
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (!deposits.Any())
                return new BaseResponse<PagedResponse<DepositAccount>>("Heç bir deposit tapılmadı", HttpStatusCode.NotFound);

            var pagedResponse = new PagedResponse<DepositAccount>(deposits, totalRecords, pageNumber, pageSize);

            return new BaseResponse<PagedResponse<DepositAccount>>(pagedResponse, "Bütün depositlər gətirildi", HttpStatusCode.OK);
        }


        public async Task<BaseResponse<DepositAccount>> GetDepositByIdAsync(Guid depositId)
        {
            var deposit = await _depositRepository.GetByIdAsync(depositId);

            if (deposit == null)
                return new BaseResponse<DepositAccount>("Deposit tapılmadı", HttpStatusCode.NotFound);

            return new BaseResponse<DepositAccount>("Deposit tapıldı",deposit,HttpStatusCode.OK);
        }

        public async Task<BaseResponse<IEnumerable<DepositAccount>>> GetDepositsByUserIdAsync(string userId)
        {
            var deposits = await _depositRepository
                .GetByFiltered(d => d.UserId == userId)
                .ToListAsync();

            if (!deposits.Any())
                return new BaseResponse<IEnumerable<DepositAccount>>("İstifadəçiyə aid deposit tapılmadı", HttpStatusCode.NotFound);

            return new BaseResponse<IEnumerable<DepositAccount>>( "İstifadəçiyə aid depositlər",deposits,HttpStatusCode.OK);
        }

        public async Task<BaseResponse<IEnumerable<DepositAccount>>> GetMyDepositsAsync(string userId)
        {
            var deposits = await _depositRepository
                .GetByFiltered(d => d.UserId == userId && d.IsClosed == false)
                .ToListAsync();

            if (!deposits.Any())
                return new BaseResponse<IEnumerable<DepositAccount>>("Sizə aid aktiv deposit tapılmadı", HttpStatusCode.NotFound);

            return new BaseResponse<IEnumerable<DepositAccount>>( "Sizin aktiv depositləriniz", deposits , HttpStatusCode.OK);
        }


    }

}
