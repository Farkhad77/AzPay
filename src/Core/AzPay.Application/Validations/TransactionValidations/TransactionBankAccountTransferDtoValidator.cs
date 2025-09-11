using AzPay.Application.DTOs.TransactionDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TransactionValidations
{
    public class TransactionBankAccountTransferDtoValidator : AbstractValidator<TransactionBankAccountTransferDto>
    {
        public TransactionBankAccountTransferDtoValidator()
        {
            RuleFor(x => x.FromAccountId)
                .NotEmpty().WithMessage("Göndərən hesab ID boş ola bilməz.");

            RuleFor(x => x.ToAccountId)
                .NotEmpty().WithMessage("Qəbul edən hesab ID boş ola bilməz.");

            RuleFor(x => x)
                .Must(x => x.FromAccountId != x.ToAccountId)
                .WithMessage("Göndərən və qəbul edən hesab eyni ola bilməz.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.")
                .LessThanOrEqualTo(20000).WithMessage("Maksimum 20,000 AZN köçürmək olar.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Açıqlama maksimum 250 simvol ola bilər.");
        }
    }
}
