using FluentValidation;

namespace CalorieCounter.Application.UseCases.UserCases.Commands.Validators
{
    public class UpdateUserWeightCommandValidator : AbstractValidator<UpdateUserWeightCommand>
    {
        public UpdateUserWeightCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id cannot be empty");
            RuleFor(x => x.Weight).PositiveFinite().WithMessage("Weight must be a finite number greater than zero");
        }
    }
}
