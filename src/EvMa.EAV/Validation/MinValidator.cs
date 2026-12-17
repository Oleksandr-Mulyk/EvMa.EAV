namespace EvMa.EAV.Validation
{
    public class MinValidator<T> : IEavValidator<T, T> where T : IComparable<T>
    {
        public MinValidator()
        {
            throw new NotImplementedException();
        }

        public virtual EavValidationError? Validate(T value, T options)
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition(T minValue)
        {
            throw new NotImplementedException();
        }
    }
}
