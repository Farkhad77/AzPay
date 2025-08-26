using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TransactionDTOs
{
    public record class TransactionCardTransferDto
    {
      
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string FromCardNumber { get; set; }
        public string ToCardNumber { get; set; }
    }
}
