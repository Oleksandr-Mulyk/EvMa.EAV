namespace EvMa.EAV
{
    /// <summary>
    /// Represents the metadata of an EAV entity type, including its identity, CLR type, and supported attribute types.
    /// </summary>
    public class EavEntityType
    {
        /// <summary>
        /// Gets the code used to identify the EAV entity type.
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Gets the CLR type of the EAV entity.
        /// </summary>
        public Type ClrType { get; }

        /// <summary>
        /// Gets the collection of CLR types supported as attribute value types for this EAV entity type.
        /// </summary>
        public IReadOnlyCollection<Type> SupportedTypes { get; }
    }
}
