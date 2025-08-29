using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.CreditDTOs
{
    public record class CreditUpdateDto
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PayableAmount { get; set; }
    }

}
