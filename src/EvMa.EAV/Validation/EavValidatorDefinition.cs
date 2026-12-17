using System.Text.Json;

namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Represents the definition of an EAV validator and its associated configuration.
    /// </summary>
    /// <remarks>
    /// A validator definition identifies a registered validator and stores its configuration
    /// independently of the validator implementation and its CLR configuration type.
    /// </remarks>
    public class EavValidatorDefinition
    {
        /// <summary>
        /// Gets the code identifying the registered validator.
        /// </summary>
        public virtual string Code { get; }

        /// <summary>
        /// Gets the JSON representation of the validator configuration.
        /// </summary>
        /// <remarks>
        /// A value of <see cref="JsonValueKind.Undefined"/> indicates that no configuration was supplied.
        /// A value of <see cref="JsonValueKind.Null"/> represents an explicitly supplied null configuration.
        /// The configuration is independent of the lifetime of any external <see cref="JsonDocument"/>.
        /// </remarks>
        public virtual JsonElement Configuration { get; }

        /// <summary>
        /// Creates a validator definition without configuration.
        /// </summary>
        /// <param name="code">The code identifying the registered validator.</param>
        /// <returns>A validator definition with the specified code and no configuration.</returns>
        public static EavValidatorDefinition Create(string code)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a validator definition with the specified configuration.
        /// </summary>
        /// <typeparam name="TOptions">The type of the validator configuration options.</typeparam>
        /// <param name="code">The code identifying the registered validator.</param>
        /// <param name="options">The configuration options to serialize.</param>
        /// <returns>A validator definition containing the specified code and serialized configuration.</returns>
        /// <remarks>
        /// The configuration may contain any valid JSON value, including an explicit null value.
        /// </remarks>
        public static EavValidatorDefinition Create<TOptions>(string code, TOptions options)
        {
            throw new NotImplementedException();
        }
    }
}
