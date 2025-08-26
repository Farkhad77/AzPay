using AzPay.Domain.Enums;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.CardDTOs
{
    public record class CardDto
    {
        public Guid Id { get; set; }
        public string CardNumber { get; set; } = null!;
        public CardStatus Status { get; set; } // Pending, Active, Blocked və s.
        public Guid BankAccountId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string UserId { get; set; }
        public string PinCode { get; set; } = null!; // 4 rəqəmli PIN kodu
        public decimal Balance { get; set; }
    }

}
