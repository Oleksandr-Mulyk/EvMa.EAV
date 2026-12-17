namespace EvMa.EAV.Validation
{
    public class RegexValidator : IEavValidator<string, string>
    {
        public RegexValidator()
        {
            throw new NotImplementedException();
        }

        public virtual EavValidationError? Validate(string value, string pattern)
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition(string pattern)
        {
            throw new NotImplementedException();
        }
    }
}
