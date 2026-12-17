using Microsoft.EntityFrameworkCore;

namespace EvMa.EAV
{
    public static class EavDbContextOptionsBuilderExtensions
    {
        public static DbContextOptionsBuilder UseEav(
            this DbContextOptionsBuilder optionsBuilder,
            Action<EavOptionsBuilder>? action
            )
        {
            throw new NotImplementedException();
        }

        public static DbContextOptionsBuilder<TContext> UseEav<TContext>(
            this DbContextOptionsBuilder<TContext> optionsBuilder,
            Action<EavOptionsBuilder>? action
            ) where TContext : DbContext
        {
            throw new NotImplementedException();
        }
    }
}
