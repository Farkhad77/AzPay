using AzPay.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.BankAccountDTOs
{
    public record class BankAccountApproveCardDto
    {
        public Guid CardId { get; set; }
        public CardStatus Status { get; set; } 
    }
}
