using FluentValidation;

namespace CalorieCounter.Application.UseCases.UserCases.Commands.Validators
{
    public class ChangeUserTargetWeightCommandValidator : AbstractValidator<ChangeUserTargetWeightCommand>
    {
        public ChangeUserTargetWeightCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id cannot be empty");
            RuleFor(x => x.TargetWeight).PositiveFiniteOrNull().WithMessage("Target weight must be empty or a finite number greater than zero");
        }
    }
}
