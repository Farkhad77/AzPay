using AzPay.Application.DTOs.TransactionDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TransactionValidations
{
    public class TransactionCardWithdrawDtoValidator : AbstractValidator<TransactionCardWithdrawDto>
    {
        public TransactionCardWithdrawDtoValidator()
        {
            RuleFor(x => x.CardNumber)
                .NotEmpty().WithMessage("Kart nömrəsi boş ola bilməz.")
                .Length(16).WithMessage("Kart nömrəsi 16 rəqəm olmalıdır.")
                .Matches("^[0-9]+$").WithMessage("Kart nömrəsi yalnız rəqəmlərdən ibarət olmalıdır.");

            RuleFor(x => x.PinCode)
                .NotEmpty().WithMessage("PIN kod boş ola bilməz.")
                .Length(4).WithMessage("PIN kod 4 rəqəmli olmalıdır.")
                .Matches("^[0-9]{4}$").WithMessage("PIN kod yalnız rəqəmlərdən ibarət olmalıdır.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.")
                .LessThanOrEqualTo(5000).WithMessage("Maksimum 5000 AZN çıxarmaq olar.");
        }
    }
}
