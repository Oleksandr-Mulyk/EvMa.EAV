using EvMa.EAV.Validation;

namespace EvMa.EAV
{
    /// <summary>
    /// Represents the metadata that defines an EAV attribute, including its value type,
    /// nullability, default value, and validation rules.
    /// </summary>
    public class EavAttributeDefinition
    {
        /// <summary>
        /// Gets the unique identifier of the attribute definition.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets the code used to identify the attribute.
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Gets the human-readable name of the attribute.
        /// </summary>
        public string DisplayName { get; }

        /// <summary>
        /// Gets the code of the EAV entity type to which the attribute belongs.
        /// </summary>
        public string EntityTypeCode { get; }

        /// <summary>
        /// Gets the code of the EAV data type associated with the attribute.
        /// </summary>
        public string DataTypeCode { get; }

        /// <summary>
        /// Gets the CLR type of the attribute value.
        /// </summary>
        public Type ValueType { get; }

        /// <summary>
        /// Gets a value indicating whether the attribute accepts <see langword="null"/> as a value.
        /// </summary>
        public bool IsNullable { get; }

        /// <summary>
        /// Gets the default value defined for the attribute.
        /// </summary>
        /// <remarks>
        /// An unspecified default value is distinct from an explicitly specified <see langword="null"/> value.
        /// </remarks>
        public OptionalValue<object?> DefaultValue { get; }

        /// <summary>
        /// Gets the collection of validator definitions associated with the attribute.
        /// </summary>
        public IReadOnlyCollection<EavValidatorDefinition> Validators { get; }
    }
}