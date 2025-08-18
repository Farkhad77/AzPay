using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.BankAccountValidations
{
    public record class BankAccountCreateDtoValidator
    {
        public string UserId { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
    }
}
