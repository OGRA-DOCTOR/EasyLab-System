using EasyLab.Core.DTOs;
using FluentValidation;

namespace EasyLab.Server.Api.Validators
{
    public class InventoryItemDtoValidator : AbstractValidator<InventoryItemDto>
    {
        public InventoryItemDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Code).MaximumLength(50);
            RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Threshold).GreaterThanOrEqualTo(0);
        }
    }
}


