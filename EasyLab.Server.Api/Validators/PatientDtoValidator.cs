using EasyLab.Core.DTOs;
using FluentValidation;

namespace EasyLab.Server.Api.Validators
{
    public class PatientDtoValidator : AbstractValidator<PatientDto>
    {
        public PatientDtoValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Phone).MaximumLength(50);
            RuleFor(x => x.AgeValue).GreaterThanOrEqualTo(0).When(x => x.AgeValue.HasValue);
        }
    }
}