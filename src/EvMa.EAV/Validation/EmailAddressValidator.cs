using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    public class EmailAddressValidator : IEavValidator<string, object?>
    {
        public EmailAddressValidator()
        {
            throw new NotImplementedException();
        }

        public virtual bool TryValidate(string value, object? options, [NotNullWhen(false)] out string? errorMessage)
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition()
        {
            throw new NotImplementedException();
        }
    }
}
