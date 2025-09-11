using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TradeValidations
{
    using AzPay.Application.DTOs.TradeDTOs;
    using FluentValidation;

    public class AddFundsFromBankDtoValidator : AbstractValidator<AddFundsFromBankDto>
    {
        public AddFundsFromBankDtoValidator()
        {
            RuleFor(x => x.IBAN)
                .NotEmpty().WithMessage("IBAN boş ola bilməz.")
                .Matches("^[A-Z0-9]+$").WithMessage("IBAN yalnız böyük hərf və rəqəmlərdən ibarət ola bilər.")
                .MinimumLength(15).WithMessage("IBAN ən azı 15 simvol olmalıdır.")
                .MaximumLength(34).WithMessage("IBAN maksimum 34 simvol ola bilər.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.")
                .LessThanOrEqualTo(100000).WithMessage("Maksimum 100,000 AZN əlavə etmək olar.");
        }
    }
}
