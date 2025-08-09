using EasyLab.Core.DTOs;
using FluentValidation;

namespace EasyLab.Server.Api.Validators
{
    public class OrderDtoValidator : AbstractValidator<OrderDto>
    {
        public OrderDtoValidator()
        {
            RuleFor(x => x.PatientId).NotEmpty();
            RuleFor(x => x.Status).MaximumLength(50);
            RuleFor(x => x.TotalPrice).GreaterThanOrEqualTo(0);
        }
    }
}


