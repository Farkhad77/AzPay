using AzPay.Application.DTOs.TradeDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TradeValidations
{
    public class TradeSellRequestDtoValidator : AbstractValidator<TradeSellRequestDto>
    {
        public TradeSellRequestDtoValidator()
        {
            RuleFor(x => x.Symbol)
                .NotEmpty().WithMessage("Symbol boş ola bilməz.");
            RuleFor(x => x.Quantity)
               .GreaterThan(0).WithMessage("Quantity 0 dan boyuk olmalidi");
        }
    }
}
