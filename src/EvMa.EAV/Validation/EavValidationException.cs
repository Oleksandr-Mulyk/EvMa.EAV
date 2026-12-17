using System;
using System.Collections.Generic;
using System.Text;

namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Represents an exception that occurs when EAV attribute validation fails.
    /// </summary>
    /// <remarks>
    /// The exception message is generated from all associated validation errors and includes their
    /// attribute codes, validator codes, and messages.
    /// Use the <see cref="Errors"/> property rather than the exception message for programmatic
    /// processing of validation errors.
    /// </remarks>
    /// <seealso cref="EavValidationError"/>
    public class EavValidationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EavValidationException"/> class
        /// with the specified validation errors.
        /// </summary>
        /// <param name="errors">The validation errors associated with the exception.</param>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="errors"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// <paramref name="errors"/> is empty or contains a <see langword="null"/> element.
        /// </exception>
        /// <remarks>
        /// An independent, immutable copy of the supplied collection is created.
        /// Subsequent modifications to the supplied collection do not affect the exception.
        /// </remarks>
        public EavValidationException(IReadOnlyList<EavValidationError> errors)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the immutable collection of validation errors associated with the exception.
        /// </summary>
        public virtual IReadOnlyList<EavValidationError> Errors { get; }
    }
}
