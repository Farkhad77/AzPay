using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.CreditDTOs
{
    public record class CreditCreateDto
    {
        public string UserId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
