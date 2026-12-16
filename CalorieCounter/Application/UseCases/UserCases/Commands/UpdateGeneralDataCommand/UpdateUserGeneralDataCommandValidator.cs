using FluentValidation;

namespace CalorieCounter.Application.UseCases.UserCases.Commands.Validators
{
    public class UpdateUserGeneralDataCommandValidator : AbstractValidator<UpdateUserGeneralDataCommand>
    {
        public UpdateUserGeneralDataCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id cannot be empty");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty");
            RuleFor(x => x.Age).GreaterThan(0).WithMessage("Age must be greater than zero");
            RuleFor(x => x.Weight).PositiveFinite().WithMessage("Weight must be a finite number greater than zero");
            RuleFor(x => x.Height).PositiveFinite().WithMessage("Height must be a finite number greater than zero");
            RuleFor(x => x.TargetWeight).PositiveFiniteOrNull().WithMessage("Target weight must be empty or a finite number greater than zero");
            RuleFor(x => x.Gender).IsInEnum().WithMessage(x => $"Unknown gender index: {(int)x.Gender}");
            RuleFor(x => x.PhysicalActivityLevel).IsInEnum().WithMessage(x => $"Unknown activity level index: {(int)x.PhysicalActivityLevel}");
        }
    }
}
