using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Defines the contract for validating EAV attribute values using a specified configuration.
    /// </summary>
    /// <typeparam name="TValue">The type of the attribute value to validate.</typeparam>
    /// <typeparam name="TOptions">The type of the validator configuration options.</typeparam>
    /// <remarks>
    /// Validation must not modify the supplied value or configuration options.
    /// Invalid configuration is considered a configuration error rather than a validation failure.
    /// </remarks>
    public interface IEavValidator<in TValue, in TOptions>
    {
        /// <summary>
        /// Determines whether the specified value satisfies the configured validation rules.
        /// </summary>
        /// <param name="value">The attribute value to validate.</param>
        /// <param name="options">The configuration options used during validation.</param>
        /// <param name="errorMessage">
        /// When this method returns, contains a non-empty validation error message if validation fails;
        /// otherwise, <see langword="null"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the value satisfies the validation rules;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// An exception is thrown if the supplied configuration is invalid.
        /// </remarks>
        public bool TryValidate(TValue value, TOptions options, [NotNullWhen(false)] out string? errorMessage);
    }
}
