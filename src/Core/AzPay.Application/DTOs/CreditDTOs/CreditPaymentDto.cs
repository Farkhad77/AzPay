using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.CreditDTOs
{
    public class CreditPaymentDto
    {
        public Guid CreditId { get; set; }
        public decimal Amount { get; set; }
        public Guid? BankAccountId { get; set; }
        public Guid? CardId { get; set; }
    }

}
