using Microsoft.EntityFrameworkCore;

namespace EvMa.EAV
{
    /// <summary>
    /// Provides extension members for configuring EAV support in Entity Framework Core.
    /// </summary>
    public static class EavDbContextOptionsBuilderExtensions
    {
        /// <param name="optionsBuilder">The builder used to configure the database context options.</param>
        extension(DbContextOptionsBuilder optionsBuilder)
        {
            /// <summary>
            /// Enables EAV support for the database context.
            /// </summary>
            /// <param name="action">
            /// An optional action used to configure EAV options. If <see langword="null"/>, the default options are used.
            /// </param>
            /// <returns>The same options builder instance so that additional configuration can be chained.</returns>
            public DbContextOptionsBuilder UseEav(Action<EavOptionsBuilder>? action = null)
            {
                throw new NotImplementedException();
            }
        }

        /// <typeparam name="TContext">The type of the database context.</typeparam>
        /// <param name="optionsBuilder">The builder used to configure the database context options.</param>
        extension<TContext>(DbContextOptionsBuilder<TContext> optionsBuilder) where TContext : DbContext
        {
            /// <summary>
            /// Enables EAV support for the database context.
            /// </summary>
            /// <param name="action">
            /// An optional action used to configure EAV options. If <see langword="null"/>, the default options are used.
            /// </param>
            /// <returns>The same options builder instance so that additional configuration can be chained.</returns>
            public DbContextOptionsBuilder<TContext> UseEav(Action<EavOptionsBuilder>? action = null)
            {
                throw new NotImplementedException();
            }
        }
    }
}
