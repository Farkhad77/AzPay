using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.BankAccountDTOs
{
    public record BankAccountWithdrawDto
    {
        public Guid BankAccountId { get; init; }
        public decimal Amount { get; init; }
    }

}
