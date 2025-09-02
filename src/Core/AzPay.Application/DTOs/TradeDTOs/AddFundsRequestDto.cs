using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TradeDTOs
{
    public record class AddFundsRequestDto
    {
        public FundingMethod Method { get; set; } // Card və ya BankAccount
        public string CardNumber { get; set; }    // Əgər Card ilə yükləyirsə
        public string IBAN { get; set; }          // Əgər BankAccount ilə yükləyirsə
        public decimal Amount { get; set; }       // Yüklənəcək məbləğ
    }
}
