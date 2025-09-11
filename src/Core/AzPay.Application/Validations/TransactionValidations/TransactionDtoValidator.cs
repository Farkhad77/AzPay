using AzPay.Application.DTOs.TransactionDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.TransactionValidations
{
    public class TransactionDtoValidator : AbstractValidator<TransactionDto>
    {
        public TransactionDtoValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Məbləğ 0-dan böyük olmalıdır.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Yanlış tranzaksiya tipi seçilib.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Açıqlama maksimum 500 simvol ola bilər.");

            RuleFor(x => x)
                .Must(HaveEitherAccountOrCard)
                .WithMessage("Tranzaksiya üçün ya hesab (Account), ya da kart (Card) məlumatı olmalıdır.");
        }
        private bool HaveEitherAccountOrCard(TransactionDto dto)
        {
            bool hasFrom = dto.FromAccountId.HasValue || dto.FromCardId.HasValue;
            bool hasTo = dto.ToAccountId.HasValue || dto.ToCardId.HasValue;

            return hasFrom && hasTo;
        }

    }

  
}
    
