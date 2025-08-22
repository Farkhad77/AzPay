using AzPay.Application.DTOs.CardDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.CardValidations
{
    public class CardDtoValidator : AbstractValidator<CardDto>
    {
        public CardDtoValidator()
        {
            RuleFor(x => x.CardNumber)
                .NotEmpty().WithMessage("Card number is required")
                .CreditCard().WithMessage("Card number must be valid");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid card status");

            RuleFor(x => x.BankAccountId)
                .NotEmpty().WithMessage("BankAccountId is required");

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("CreatedAt cannot be in the future");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");

            RuleFor(x => x.PinCode)
                .NotEmpty().WithMessage("Pin code is required")
                .Length(4).WithMessage("Pin code must be exactly 4 digits")
                .Matches("^[0-9]{4}$").WithMessage("Pin code must contain only digits");
        }
    }
}
