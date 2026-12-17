using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Validates attribute values against configurable minimum and maximum value constraints.
    /// </summary>
    /// <typeparam name="T">The type of the comparable attribute value.</typeparam>
    /// <remarks>
    /// Both range boundaries are inclusive and optional.
    /// Undefined boundaries impose no constraints.
    /// If neither boundary is defined, any value is accepted.
    /// Explicitly defined null boundaries are not permitted.
    /// Values are compared using <see cref="IComparable{T}.CompareTo(T)"/>.
    /// </remarks>
    public class RangeValidator<T> : IEavValidator<T, RangeValidatorOptions<T>> where T : IComparable<T>
    {
        /// <summary>
        /// Represents the registered code of the range validator.
        /// </summary>
        /// <remarks>
        /// The code is shared by all constructed types of <see cref="RangeValidator{T}"/>.
        /// Each registered validator is identified by its code and attribute value type.
        /// </remarks>
        public const string Code = "Eav.Range";

        /// <summary>
        /// Initializes a new instance of the <see cref="RangeValidator{T}"/> class.
        /// </summary>
        public RangeValidator()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="options"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// A defined boundary is <see langword="null"/>, or the minimum boundary exceeds the maximum boundary.
        /// </exception>
        public virtual bool TryValidate(
            T value,
            RangeValidatorOptions<T> options,
            [NotNullWhen(false)] out string? errorMessage
            )
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a validator definition with the specified minimum and maximum value constraints.
        /// </summary>
        /// <param name="minValue">
        /// The inclusive minimum value, or an undefined optional value if no minimum is required.
        /// </param>
        /// <param name="maxValue">
        /// The inclusive maximum value, or an undefined optional value if no maximum is required.
        /// </param>
        /// <returns>A validator definition identified by <see cref="Code"/> with the specified constraints.</returns>
        /// <exception cref="ArgumentException">
        /// A defined boundary is <see langword="null"/>, or <paramref name="minValue"/> exceeds
        /// <paramref name="maxValue"/>.
        /// </exception>
        public static EavValidatorDefinition CreateDefinition(
            OptionalValue<T> minValue = default,
            OptionalValue<T> maxValue = default
            )
        {
            throw new NotImplementedException();
        }
    }
}
