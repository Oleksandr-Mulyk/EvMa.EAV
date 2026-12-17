using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Validates string attribute values against configurable minimum and maximum length constraints.
    /// </summary>
    /// <remarks>
    /// Both length boundaries are inclusive and optional.
    /// If neither boundary is specified, any string length is accepted.
    /// Length is measured using <see cref="string.Length"/> without trimming or normalization.
    /// </remarks>
    public class LengthValidator : IEavValidator<string, LengthValidatorOptions>
    {
        /// <summary>
        /// Represents the registered code of the length validator.
        /// </summary>
        public const string Code = "Eav.Length";

        /// <summary>
        /// Initializes a new instance of the <see cref="LengthValidator"/> class.
        /// </summary>
        public LengthValidator()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="options"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The configured minimum or maximum length is negative.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// The configured minimum length exceeds the configured maximum length.
        /// </exception>
        public virtual bool TryValidate(
            string value,
            LengthValidatorOptions options,
            [NotNullWhen(false)] out string? errorMessage
            )
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a validator definition with the specified minimum and maximum length constraints.
        /// </summary>
        /// <param name="minLength">
        /// The inclusive minimum length, or <see langword="null"/> if no minimum length is required.
        /// </param>
        /// <param name="maxLength">
        /// The inclusive maximum length, or <see langword="null"/> if no maximum length is required.
        /// </param>
        /// <returns>A validator definition identified by <see cref="Code"/> with the specified constraints.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="minLength"/> or <paramref name="maxLength"/> is negative.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="minLength"/> exceeds <paramref name="maxLength"/>.
        /// </exception>
        public static EavValidatorDefinition CreateDefinition(int? minLength = null, int? maxLength = null)
        {
            throw new NotImplementedException();
        }
    }
}
