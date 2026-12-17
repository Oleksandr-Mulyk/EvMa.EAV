using System.Text.RegularExpressions;

namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Represents the configuration options for the <see cref="RegexValidator"/>.
    /// </summary>
    /// <remarks>
    /// The pattern and matching options must satisfy the standard .NET regular expression requirements.
    /// The match timeout must be finite and within the range supported by <see cref="Regex"/>.
    /// </remarks>
    public record RegexValidatorOptions
    {
        /// <summary>
        /// Gets the regular expression pattern to match.
        /// </summary>
        /// <remarks>
        /// An empty pattern is permitted.
        /// </remarks>
        public required string Pattern { get; init; }

        /// <summary>
        /// Gets the options controlling regular expression matching.
        /// </summary>
        /// <value>The default value is <see cref="RegexOptions.None"/>.</value>
        public RegexOptions Options { get; init; } = RegexOptions.None;

        /// <summary>
        /// Gets the maximum duration of a regular expression matching operation.
        /// </summary>
        /// <value>The default value is one second.</value>
        /// <remarks>
        /// The timeout must be positive and within the range supported by <see cref="Regex"/>.
        /// An infinite timeout is not permitted.
        /// </remarks>
        public TimeSpan MatchTimeout { get; init; } = TimeSpan.FromSeconds(1);
    }
}
