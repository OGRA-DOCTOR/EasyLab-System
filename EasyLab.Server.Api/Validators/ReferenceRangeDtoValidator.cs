using EasyLab.Core.DTOs;
using FluentValidation;

namespace EasyLab.Server.Api.Validators
{
    public class ReferenceRangeDtoValidator : AbstractValidator<ReferenceRangeDto>
    {
        public ReferenceRangeDtoValidator()
        {
            RuleFor(x => x.TestId).NotEmpty();
            RuleFor(x => x.Min).LessThanOrEqualTo(x => x.Max).When(x => x.Min.HasValue && x.Max.HasValue);
            RuleFor(x => x.Unit).MaximumLength(50);
            RuleFor(x => x.Gender).Must(g => g == null || g == "M" || g == "F").WithMessage("Gender must be M or F or null");
        }
    }
}


