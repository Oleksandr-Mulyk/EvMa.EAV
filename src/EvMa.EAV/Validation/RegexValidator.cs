using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    public class RegexValidator : IEavValidator<string, string>
    {
        public RegexValidator()
        {
            throw new NotImplementedException();
        }

        public virtual bool TryValidate(string value, string pattern, [NotNullWhen(false)] out string? errorMessage)
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition(string pattern)
        {
            throw new NotImplementedException();
        }
    }
}
