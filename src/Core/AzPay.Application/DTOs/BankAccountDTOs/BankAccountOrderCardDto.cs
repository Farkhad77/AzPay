using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.BankAccountDTOs
{
    public record class BankAccountOrderCardDto
    {
        public Guid BankAccountId { get; set; }
        public string PinCode { get; set; } = null!; // 4 rəqəmli PIN kodu
    }
}
