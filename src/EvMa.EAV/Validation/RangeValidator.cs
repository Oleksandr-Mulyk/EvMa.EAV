namespace EvMa.EAV.Validation
{
    public class RangeValidator<T> : IEavValidator<T, RangeValidatorOptions<T>> where T : IComparable<T>
    {
        public RangeValidator()
        {
            throw new NotImplementedException();
        }

        public virtual EavValidationError? Validate(T value, RangeValidatorOptions<T> options)
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition(
            OptionalValue<T> minValue = default,
            OptionalValue<T> maxValue = default
            )
        {
            throw new NotImplementedException();
        }
    }
}
