using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.BankAccountDTOs
{
    public record BankAccountDto
    {
        public Guid Id { get; init; }
        public string IBAN { get; init; } = default!;
        public string UserId { get; init; } = default!;
        public DateTime CreatedAt { get; init; }
        public decimal Balance { get; init; }
    }
}
