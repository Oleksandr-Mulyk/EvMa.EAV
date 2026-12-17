namespace EvMa.EAV.Validation
{
    public class LengthValidator<T> : IEavValidator<string, LengthValidatorOptions>
    {
        public LengthValidator()
        {
            throw new NotImplementedException();
        }
        public virtual EavValidationError? Validate(string value, LengthValidatorOptions options)
        {
            throw new NotImplementedException();
        }
        public static EavValidatorDefinition CreateDefinition(int minLength, int maxLength)
        {
            throw new NotImplementedException();
        }
    }
}
