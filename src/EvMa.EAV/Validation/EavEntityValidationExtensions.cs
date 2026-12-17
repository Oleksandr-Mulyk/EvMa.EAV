namespace EvMa.EAV.Validation
{
    /// <summary>
    /// Provides extension members for validating the attribute values of EAV entities.
    /// </summary>
    /// <remarks>
    /// Validation operates on effective attribute values. If an attribute value has not been explicitly
    /// set, its default value is used when defined.
    /// An undefined or null effective value is invalid for a non-nullable attribute.
    /// All applicable validation rules are evaluated without stopping at the first validation error.
    /// Validation does not modify attribute values, attribute set assignments, or entity tracking state.
    /// </remarks>
    public static class EavEntityValidationExtensions
    {
        /// <param name="entity">The EAV entity whose attribute values are to be validated.</param>
        extension(IEavEntity entity)
        {
            /// <summary>
            /// Validates the effective value of the specified attribute against its validation rules.
            /// </summary>
            /// <param name="attributeCode">The code identifying the attribute to validate.</param>
            /// <returns>
            /// A read-only list of all validation errors, or an empty list if no validation errors are found.
            /// </returns>
            /// <remarks>
            /// The specified attribute must be available to the entity.
            /// An exception is thrown if the attribute is unavailable.
            /// </remarks>
            public IReadOnlyList<EavValidationError> ValidateAttribute(string attributeCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Validates the effective values of all attributes available to the entity.
            /// </summary>
            /// <returns>
            /// A read-only list of all validation errors, or an empty list if no validation errors are found.
            /// </returns>
            public IReadOnlyList<EavValidationError> ValidateAttributes()
            {
                throw new NotImplementedException();
            }
        }
    }
}
