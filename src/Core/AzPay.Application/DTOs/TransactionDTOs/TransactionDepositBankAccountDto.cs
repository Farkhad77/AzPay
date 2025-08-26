using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TransactionDTOs
{
    public record class TransactionDepositBankAccountDto
    {

        public Guid BankAccountId { get; set; }
        public decimal Amount { get; set; }
    }
}
