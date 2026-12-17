namespace EvMa.EAV.Validation
{
    public class MinLengthValidator<T> : IEavValidator<string, int>
    {
        public MinLengthValidator()
        {
            throw new NotImplementedException();
        }
        public virtual EavValidationError? Validate(string value, int minLength)
        {
            throw new NotImplementedException();
        }
        public static EavValidatorDefinition CreateDefinition(int minLength)
        {
            throw new NotImplementedException();
        }
    }
}
