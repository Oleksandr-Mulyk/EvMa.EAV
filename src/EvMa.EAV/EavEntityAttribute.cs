namespace EvMa.EAV
{
    /// <summary>
    /// Marks a class as an EAV entity type and specifies its EAV entity type code.
    /// </summary>
    /// <param name="code">The code used to identify the EAV entity type.</param>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class EavEntityAttribute(string code) : Attribute
    {
        /// <summary>
        /// Gets the code used to identify the EAV entity type.
        /// </summary>
        public string Code { get; } = code;
    }
}
