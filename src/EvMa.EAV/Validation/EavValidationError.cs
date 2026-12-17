namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Represents a validation error associated with an EAV attribute.
    /// </summary>
    public record EavValidationError
    {
        /// <summary>
        /// Gets the code identifying the attribute that failed validation.
        /// </summary>
        public required string AttributeCode { get; init; }

        /// <summary>
        /// Gets the code identifying the validator or built-in validation rule that reported the error.
        /// </summary>
        /// <remarks>
        /// Codes beginning with the <c>Eav.</c> prefix are reserved for built-in EAV validation rules.
        /// Use this property rather than <see cref="Message"/> to identify the validation rule programmatically.
        /// </remarks>
        public required string ValidatorCode { get; init; }

        /// <summary>
        /// Gets the human-readable message describing the validation error.
        /// </summary>
        /// <remarks>
        /// The message may be localized and should not be used to identify the validation rule programmatically.
        /// </remarks>
        public required string Message { get; init; }
    }
}
