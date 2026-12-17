using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Validates string attribute values against the standard .NET email address validation rules.
    /// </summary>
    /// <remarks>
    /// Validation uses <see cref="System.ComponentModel.DataAnnotations.EmailAddressAttribute"/>.
    /// It checks the address format without verifying the existence or availability of the mailbox.
    /// This validator does not require configuration.
    /// </remarks>
    public class EmailAddressValidator : IEavValidator<string, object?>
    {
        /// <summary>
        /// Represents the registered code of the email address validator.
        /// </summary>
        public const string Code = "Eav.EmailAddress";

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailAddressValidator"/> class.
        /// </summary>
        public EmailAddressValidator()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        /// <remarks>
        /// An empty string is considered invalid.
        /// The <paramref name="options"/> parameter is ignored.
        /// Nullability is handled separately by the EAV validation mechanism.
        /// </remarks>
        public virtual bool TryValidate(string value, object? options, [NotNullWhen(false)] out string? errorMessage)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a validator definition for email address validation.
        /// </summary>
        /// <returns>
        /// A validator definition identified by <see cref="Code"/> without configuration.
        /// </returns>
        public static EavValidatorDefinition CreateDefinition()
        {
            throw new NotImplementedException();
        }
    }
}
