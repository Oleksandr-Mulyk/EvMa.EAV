namespace EvMa.EAV
{
    /// <summary>
    /// Defines the contract for an entity that supports EAV attributes and attribute sets.
    /// </summary>
    /// <seealso cref="EavEntity"/>
    public interface IEavEntity
    {
        /// <summary>
        /// Gets the code identifying the EAV entity type to which this entity belongs.
        /// </summary>
        public string EavCode { get; }

        /// <summary>
        /// Gets the EAV state associated with the entity.
        /// </summary>
        public EavEntityState EavState { get; }

        /// <summary>
        /// Gets the accessor for reading and modifying the attribute values of the entity.
        /// </summary>
        public EavAttributeValues AttributeValues { get; }
    }
}
