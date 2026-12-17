using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV
{
    /// <summary>
    /// Represents a value that may be defined or undefined, independently of whether it is <see langword="null"/>.
    /// </summary>
    /// <typeparam name="T">The type of the optional value.</typeparam>
    /// <remarks>
    /// A defined value may be <see langword="null"/> if permitted by <typeparamref name="T"/>.
    /// The default instance of this structure represents an undefined value.
    /// </remarks>
    public readonly record struct OptionalValue<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OptionalValue{T}"/> structure with a defined value.
        /// </summary>
        /// <param name="value">The value to represent.</param>
        public OptionalValue(T value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets a value indicating whether a value has been defined.
        /// </summary>
        public bool IsDefined { get; }

        /// <summary>
        /// Gets the defined value.
        /// </summary>
        /// <exception cref="InvalidOperationException">The value is undefined.</exception>
        public T Value => throw new NotImplementedException();

        /// <summary>
        /// Gets an instance representing an undefined value.
        /// </summary>
        public static OptionalValue<T> None => default;

        /// <summary>
        /// Creates an instance representing the specified defined value.
        /// </summary>
        /// <param name="value">The value to represent.</param>
        /// <returns>An instance containing the specified value.</returns>
        public static OptionalValue<T> From(T value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Attempts to get the defined value.
        /// </summary>
        /// <param name="value">
        /// When this method returns, contains the defined value if one exists;
        /// otherwise, the default value of <typeparamref name="T"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if a value is defined; otherwise, <see langword="false"/>.
        /// </returns>
        public bool TryGetValue([MaybeNullWhen(false)] out T value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the defined value or the default value of the underlying type if no value is defined.
        /// </summary>
        /// <returns>The defined value if one exists; otherwise, the default value of <typeparamref name="T"/>.</returns>
        [return: MaybeNull]
        public T GetValueOrDefault()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the defined value or the specified fallback value if no value is defined.
        /// </summary>
        /// <param name="defaultValue">The value to return if no value is defined.</param>
        /// <returns>The defined value if one exists; otherwise, <paramref name="defaultValue"/>.</returns>
        public T GetValueOrDefault(T defaultValue)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Converts the specified value to an instance representing a defined value.
        /// </summary>
        /// <param name="value">The value to represent.</param>
        /// <returns>An instance containing the specified value.</returns>
        public static implicit operator OptionalValue<T>(T value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Converts the specified optional value to its underlying value.
        /// </summary>
        /// <param name="value">The optional value to convert.</param>
        /// <returns>The defined value of <paramref name="value"/>.</returns>
        /// <exception cref="InvalidOperationException">The specified optional value is undefined.</exception>
        public static explicit operator T(OptionalValue<T> value)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns a string representation of the current optional value.
        /// </summary>
        /// <returns>
        /// The string representation of the defined value, or <see cref="string.Empty"/> if the value is
        /// undefined, is <see langword="null"/>, or its string representation is <see langword="null"/>.
        /// </returns>
        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}
