namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Represents the configuration options for the <see cref="RangeValidator{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the comparable attribute value.</typeparam>
    /// <remarks>
    /// Both range boundaries are inclusive and optional.
    /// Undefined boundaries impose no constraints.
    /// Explicitly defined null boundaries are not permitted.
    /// If both boundaries are defined, the minimum value must not exceed the maximum value.
    /// If neither boundary is defined, any value is accepted.
    /// </remarks>
    public record RangeValidatorOptions<T> where T : IComparable<T>
    {
        /// <summary>
        /// Gets the inclusive minimum value, or an undefined optional value if no minimum is required.
        /// </summary>
        public OptionalValue<T> Min { get; init; }

        /// <summary>
        /// Gets the inclusive maximum value, or an undefined optional value if no maximum is required.
        /// </summary>
        public OptionalValue<T> Max { get; init; }
    }
}
