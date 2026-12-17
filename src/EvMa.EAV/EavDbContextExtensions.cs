using Microsoft.EntityFrameworkCore;

namespace EvMa.EAV
{
    /// <summary>
    /// Provides extension members for accessing EAV metadata and catalogs through a <see cref="DbContext"/>.
    /// </summary>
    public static class EavDbContextExtensions
    {
        /// <param name="context">The database context associated with the EAV operations.</param>
        extension(DbContext context)
        {
            /// <summary>
            /// Gets the metadata for all EAV entity types configured in the database context.
            /// </summary>
            /// <returns>A read-only collection of configured EAV entity types.</returns>
            public IReadOnlyCollection<EavEntityType> GetEavEntityTypes()
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Gets the EAV catalog associated with the specified entity type.
            /// </summary>
            /// <typeparam name="TEntity">The CLR type of the EAV entity.</typeparam>
            /// <returns>The EAV catalog for <typeparamref name="TEntity"/>.</returns>
            public EavCatalog Eav<TEntity>() where TEntity : class, IEavEntity
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Gets the EAV catalog associated with the specified entity type.
            /// </summary>
            /// <param name="entityType">The CLR type of the EAV entity.</param>
            /// <returns>The EAV catalog for <paramref name="entityType"/>.</returns>
            public EavCatalog Eav(Type entityType)
            {
                throw new NotImplementedException();
            }
        }
    }
}
