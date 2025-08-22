using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.CardDTOs
{
    public record class CardUpdateDto
    {
        public string NewPinCode { get; set; } = null!;
    }
}
