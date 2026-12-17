namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Represents the configuration options for the <see cref="LengthValidator"/>.
    /// </summary>
    /// <remarks>
    /// Both length boundaries are inclusive and optional.
    /// Specified boundaries must be non-negative.
    /// If both boundaries are specified, the minimum length must not exceed the maximum length.
    /// If neither boundary is specified, any string length is accepted.
    /// </remarks>
    public record LengthValidatorOptions
    {
        /// <summary>
        /// Gets the inclusive minimum length, or <see langword="null"/> if no minimum length is required.
        /// </summary>
        public int? MinLength { get; init; }

        /// <summary>
        /// Gets the inclusive maximum length, or <see langword="null"/> if no maximum length is required.
        /// </summary>
        public int? MaxLength { get; init; }
    }
}
