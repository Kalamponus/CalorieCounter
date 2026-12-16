using FluentValidation;

namespace CalorieCounter.Application
{
    public static class ValidationRules
    {
        public static IRuleBuilderOptions<T, float> PositiveFinite<T>(this IRuleBuilder<T, float> rule)
        {
            return rule.Must(IsPositiveFinite);
        }

        public static IRuleBuilderOptions<T, float?> PositiveFiniteOrNull<T>(this IRuleBuilder<T, float?> rule)
        {
            return rule.Must(value => value is null || IsPositiveFinite(value.Value));
        }

        private static bool IsPositiveFinite(float number)
        {
            return float.IsFinite(number) && number > 0;
        }
    }
}
