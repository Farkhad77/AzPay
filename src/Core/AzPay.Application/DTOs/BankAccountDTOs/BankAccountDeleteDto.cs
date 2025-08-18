using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.BankAccountDTOs
{
    public record class BankAccountDeleteDto
    {
        public Guid Id { get; set; } 
    }
}
