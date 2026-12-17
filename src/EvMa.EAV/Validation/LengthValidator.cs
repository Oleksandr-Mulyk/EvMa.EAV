using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    public class LengthValidator : IEavValidator<string, LengthValidatorOptions>
    {
        public LengthValidator()
        {
            throw new NotImplementedException();
        }

        public virtual bool TryValidate(
            string value,
            LengthValidatorOptions options,
            [NotNullWhen(false)] out string? errorMessage
            )
        {
            throw new NotImplementedException();
        }

        public static EavValidatorDefinition CreateDefinition(int? minLength = null, int? maxLength = null)
        {
            throw new NotImplementedException();
        }
    }
}
