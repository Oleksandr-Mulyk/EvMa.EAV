namespace EvMa.EAV.Validation
{
    public class MaxLengthValidator<T> : IEavValidator<string, int>
    {
        public MaxLengthValidator()
        {
            throw new NotImplementedException();
        }
        public virtual EavValidationError? Validate(string value, int maxLength)
        {
            throw new NotImplementedException();
        }
        public static EavValidatorDefinition CreateDefinition(int maxLength)
        {
            throw new NotImplementedException();
        }
    }
}
