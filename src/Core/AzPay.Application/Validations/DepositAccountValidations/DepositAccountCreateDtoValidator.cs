using AzPay.Application.DTOs.DepositAccountDTOs;
using AzPay.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.DepositAccountValidations
{
    public class DepositAccountCreateDtoValidator : AbstractValidator<DepositAccountCreateDto>
    {
        public DepositAccountCreateDtoValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.")
                .LessThanOrEqualTo(100000).WithMessage("Maksimum məbləğ 100,000 AZN ola bilər.");

            RuleFor(x => x.Term)
                .IsInEnum().WithMessage("Yanlış müddət seçilib."); // 3,6,12,18,24 ay yoxlanacaq

            RuleFor(x => x.IBAN)
                .NotEmpty().WithMessage("IBAN boş ola bilməz.")
                .Matches("^[A-Z0-9]+$").WithMessage("IBAN yalnız böyük hərf və rəqəmlərdən ibarət olmalıdır.")
                .MinimumLength(15).WithMessage("IBAN ən azı 15 simvol olmalıdır.")
                .MaximumLength(34).WithMessage("IBAN maksimum 34 simvol ola bilər.");
        }
    }
}
