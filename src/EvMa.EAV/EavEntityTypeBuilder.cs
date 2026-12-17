namespace EvMa.EAV
{
    /// <summary>
    /// Provides a fluent API for configuring the supported attribute value types of an EAV entity type.
    /// </summary>
    /// <typeparam name="TEntity">The CLR type of the EAV entity being configured.</typeparam>
    /// <remarks>
    /// Unless explicitly configured, the entity type uses the globally configured set of supported types.
    /// Configuration specific to the entity type does not affect the global configuration.
    /// </remarks>
    public class EavEntityTypeBuilder<TEntity> where TEntity : class, IEavEntity
    {
        /// <summary>
        /// Adds the specified CLR type to the current set of supported attribute value types.
        /// </summary>
        /// <typeparam name="T">The CLR type to add.</typeparam>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        /// <remarks>
        /// If the specified type is already supported, the set of supported types remains unchanged.
        /// </remarks>
        public virtual EavEntityTypeBuilder<TEntity> AddType<T>()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Adds the specified CLR type to the current set of supported attribute value types.
        /// </summary>
        /// <param name="type">The CLR type to add.</param>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        /// <remarks>
        /// If the specified type is already supported, the set of supported types remains unchanged.
        /// </remarks>
        public virtual EavEntityTypeBuilder<TEntity> AddType(Type type)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Replaces the current set of supported attribute value types with the specified CLR types.
        /// </summary>
        /// <param name="types">The CLR types to support.</param>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        /// <remarks>
        /// Subsequent calls to <see cref="AddType(Type)"/> extend the specified set of supported types.
        /// </remarks>
        public virtual EavEntityTypeBuilder<TEntity> UseTypes(IEnumerable<Type> types)
        {
            throw new NotImplementedException();
        }
    }
}
