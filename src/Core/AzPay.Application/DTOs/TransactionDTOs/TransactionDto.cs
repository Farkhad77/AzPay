using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.TransactionDTOs
{
    public class TransactionDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }

        public Guid? FromAccountId { get; set; }
        public Guid? ToAccountId { get; set; }

        public Guid? FromCardId { get; set; }
        public Guid? ToCardId { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? Description { get; set; }
       
    }

}
