using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Domain.Entities
{
    public class DepositAccount : BaseEntity
    {
        public string UserId { get; set; }
        public decimal Principal { get; set; }       // yatırılan əsas məbləğ
        public decimal InterestRate { get; set; }    // illik faiz (məs: 5%)
        public DepositTerm Term { get; set; }          // müddət (ayla)
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsClosed { get; set; } = false;  // müddət bitəndə bağlanır
        public decimal ExpectedInterest { get; set; }
    }

}
