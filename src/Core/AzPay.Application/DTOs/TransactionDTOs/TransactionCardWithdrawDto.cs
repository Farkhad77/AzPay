using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TransactionDTOs
{
    public record class TransactionCardWithdrawDto
    {
        public string CardNumber { get; set; } = null!;
        public string PinCode { get; set; }
        public decimal Amount { get; set; }
    }
}
