namespace EvMa.EAV.Validation
{
    public class EmailAddressValidator : IEavValidator<string, object?>
    {
        public EmailAddressValidator()
        {
            throw new NotImplementedException();
        }

        public virtual EavValidationError? Validate(string value, object? options)
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition()
        {
            throw new NotImplementedException();
        }
    }
}
