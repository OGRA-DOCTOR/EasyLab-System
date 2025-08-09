using EasyLab.Core.DTOs;
using FluentValidation;

namespace EasyLab.Server.Api.Validators
{
    public class OrderLineDtoValidator : AbstractValidator<OrderLineDto>
    {
        public OrderLineDtoValidator()
        {
            RuleFor(x => x.OrderId).NotEmpty();
            RuleFor(x => x.TestId).NotEmpty();
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Status).MaximumLength(50);
        }
    }
}


