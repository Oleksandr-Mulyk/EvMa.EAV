namespace EvMa.EAV.Validation
{
    public class MaxValidator<T> : IEavValidator<T, T> where T : IComparable<T>
    {
        public MaxValidator()
        {
            throw new NotImplementedException();
        }

        public virtual EavValidationError? Validate(T value, T options)
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition(T maxValue)
        {
            throw new NotImplementedException();
        }
    }
}
