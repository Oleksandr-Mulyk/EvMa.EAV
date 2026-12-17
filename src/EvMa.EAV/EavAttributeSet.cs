namespace EvMa.EAV
{
    /// <summary>
    /// Represents a named collection of EAV attribute definitions associated with an EAV entity type.
    /// </summary>
    public class EavAttributeSet
    {
        /// <summary>
        /// Gets the unique identifier of the attribute set.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets the code used to identify the attribute set.
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Gets the human-readable name of the attribute set.
        /// </summary>
        public string DisplayName { get; }

        /// <summary>
        /// Gets the code of the EAV entity type to which the attribute set belongs.
        /// </summary>
        public string EntityTypeCode { get; }

        /// <summary>
        /// Gets the collection of attribute definitions included in the attribute set.
        /// </summary>
        public IReadOnlyCollection<EavAttributeDefinition> Attributes { get; }
    }
}
