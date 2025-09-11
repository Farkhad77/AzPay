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
            RuleFor(x => x.TradeId)
                .NotEmpty().WithMessage("Trade ID boş ola bilməz.");
        }
    }
}
