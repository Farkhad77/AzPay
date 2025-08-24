using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TransactionDTOs
{
    public record class TransactionCardTransferDto
    {
        public Guid FromCardId { get; set; }
        public Guid ToCardId { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
