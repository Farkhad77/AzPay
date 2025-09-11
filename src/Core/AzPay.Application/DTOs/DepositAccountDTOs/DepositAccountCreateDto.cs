using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.DepositAccountDTOs
{
    public class DepositAccountCreateDto
    {
        public decimal Amount { get; set; }
        public DepositTerm Term { get; set; } // 3,6,12,18,24 ay
        public string IBAN { get; set; }
    }

}
