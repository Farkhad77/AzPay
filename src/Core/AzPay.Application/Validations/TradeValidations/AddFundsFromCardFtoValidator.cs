using AzPay.Application.DTOs.TradeDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TradeValidations
{
    public class AddFundsFromCardDtoValidator : AbstractValidator<AddFundsFromCardDto>
    {
        public AddFundsFromCardDtoValidator()
        {
            RuleFor(x => x.CardNumber)
                .NotEmpty().WithMessage("Kart nömrəsi boş ola bilməz.")
                .Length(16).WithMessage("Kart nömrəsi 16 rəqəm olmalıdır.")
                .Matches("^[0-9]+$").WithMessage("Kart nömrəsi yalnız rəqəmlərdən ibarət olmalıdır.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.")
                .LessThanOrEqualTo(10000).WithMessage("Maksimum 10,000 AZN əlavə etmək olar.");
        }
    }
}
