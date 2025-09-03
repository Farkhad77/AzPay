using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TradeDTOs
{
    public record class AddFundsFromBankDto
    {
        public string IBAN { get; set; }
        public decimal Amount { get; set; }
    }
}
