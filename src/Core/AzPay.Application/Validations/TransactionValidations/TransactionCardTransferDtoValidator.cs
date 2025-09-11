using AzPay.Application.DTOs.TransactionDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TransactionValidations
{
    public class TransactionCardTransferDtoValidator : AbstractValidator<TransactionCardTransferDto>
    {
        public TransactionCardTransferDtoValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.")
                .LessThanOrEqualTo(10000).WithMessage("Maksimum 10,000 AZN köçürmək olar.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Açıqlama maksimum 250 simvol ola bilər.");

            RuleFor(x => x.FromCardNumber)
                .NotEmpty().WithMessage("Göndərən kart nömrəsi boş ola bilməz.")
                .Length(16).WithMessage("Kart nömrəsi 16 rəqəm olmalıdır.")
                .Matches("^[0-9]+$").WithMessage("Kart nömrəsi yalnız rəqəmlərdən ibarət olmalıdır.");

            RuleFor(x => x.ToCardNumber)
                .NotEmpty().WithMessage("Qəbul edən kart nömrəsi boş ola bilməz.")
                .Length(16).WithMessage("Kart nömrəsi 16 rəqəm olmalıdır.")
                .Matches("^[0-9]+$").WithMessage("Kart nömrəsi yalnız rəqəmlərdən ibarət olmalıdır.");

            RuleFor(x => x)
                .Must(x => x.FromCardNumber != x.ToCardNumber)
                .WithMessage("Göndərən və qəbul edən kart nömrəsi eyni ola bilməz.");
        }
    }
}
