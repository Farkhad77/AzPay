using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.CreditDTOs
{
    public record class CreditDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }   // string tipə görə
        public DateTime IssuedAtUtc { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PayableAmount { get; set; }
    }
}
