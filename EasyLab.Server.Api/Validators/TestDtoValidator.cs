using EasyLab.Core.DTOs;
using FluentValidation;

namespace EasyLab.Server.Api.Validators
{
    public class TestDtoValidator : AbstractValidator<TestDto>
    {
        public TestDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Code).MaximumLength(50);
            RuleFor(x => x.Unit).MaximumLength(50);
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DurationEstMinutes).GreaterThanOrEqualTo(0);
        }
    }
}


