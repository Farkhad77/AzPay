using AzPay.Application.DTOs.PortfolioAssetDto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Validations.PortfolioAssetValidations
{
    public class PortfolioAssetDtoValidator : AbstractValidator<PortfolioAssetDto>
    {
        public PortfolioAssetDtoValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");

            RuleFor(x => x.AssetId)
                .NotEmpty().WithMessage("AssetId is required");

            RuleFor(x => x.AssetName)
                .NotEmpty().WithMessage("Asset name is required")
                .MaximumLength(100).WithMessage("Asset name must not exceed 100 characters");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0");

            RuleFor(x => x.AveragePrice)
                .GreaterThanOrEqualTo(0).WithMessage("Average price must be greater than or equal to 0");

            RuleFor(x => x.CreatedAt)
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("CreatedAt cannot be in the future");
        }
    }
}
