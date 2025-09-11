using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TransactionValidations
{
    public class TransactionDepositBankAccountDto : AbstractValidator<TransactionDepositBankAccountDto>
    {
        public TransactionDepositBankAccountDto()
        {
            RuleFor(x => x.BankAccountId)
                .NotEmpty().WithMessage("Bank hesab ID-si boş ola bilməz.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.");
        }
    }
}
