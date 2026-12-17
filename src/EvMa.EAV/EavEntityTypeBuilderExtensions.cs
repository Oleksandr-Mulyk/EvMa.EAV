using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvMa.EAV
{
    /// <summary>
    /// Provides extension members for configuring EAV support for individual entity types in Entity Framework Core.
    /// </summary>
    public static class EavEntityTypeBuilderExtensions
    {
        /// <typeparam name="TEntity">The CLR type of the EAV entity being configured.</typeparam>
        /// <param name="entityTypeBuilder">The builder used to configure the entity type.</param>
        extension<TEntity>(EntityTypeBuilder<TEntity> entityTypeBuilder) where TEntity : class, IEavEntity
        {
            /// <summary>
            /// Enables EAV support for the entity type using the globally configured set of supported types.
            /// </summary>
            /// <returns>A builder for further configuration of the EAV entity type.</returns>
            public EavEntityTypeBuilder<TEntity> UseEav()
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Enables EAV support for the entity type using the specified set of supported attribute value types.
            /// </summary>
            /// <param name="types">The CLR types to support instead of the globally configured types.</param>
            /// <returns>A builder for further configuration of the EAV entity type.</returns>
            public EavEntityTypeBuilder<TEntity> UseEav(IEnumerable<Type> types)
            {
                throw new NotImplementedException();
            }
        }
    }
}
