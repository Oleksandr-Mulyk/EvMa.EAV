namespace EvMa.EAV
{
    /// <summary>
    /// Provides access to the values of EAV attributes by their codes.
    /// </summary>
    public class EavAttributeValues
    {
        /// <summary>
        /// Gets or sets the value of the attribute with the specified code.
        /// </summary>
        /// <param name="code">The code of the attribute.</param>
        /// <value>The attribute value, which may be <see langword="null"/>.</value>
        public virtual object? this[string code]
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }
    }
}
