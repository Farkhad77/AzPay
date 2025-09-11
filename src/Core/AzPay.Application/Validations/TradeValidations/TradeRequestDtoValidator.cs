using AzPay.Application.DTOs.TradeDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TradeValidations
{
    public class TradeRequestDtoValidator : AbstractValidator<TradeRequestDto>
    {
        public TradeRequestDtoValidator()
        {
            RuleFor(x => x.Symbol)
                .NotEmpty().WithMessage("Simvol boş ola bilməz.")
                .Matches("^[A-Z0-9]+$").WithMessage("Simvol yalnız böyük hərf və rəqəmlərdən ibarət ola bilər.")
                .MaximumLength(10).WithMessage("Simvol maksimum 10 simvol ola bilər.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Miqdar 0-dan böyük olmalıdır.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Yanlış ticarət tipi seçilib."); // Buy / Sell yoxlanır
        }
    }
}
