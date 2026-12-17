using Microsoft.EntityFrameworkCore;

namespace EvMa.EAV
{
    public static class EavDbContextOptionsBuilderExtensions
    {
        extension(DbContextOptionsBuilder optionsBuilder)
        {
            public DbContextOptionsBuilder UseEav(Action<EavOptionsBuilder>? action = null)
            {
                throw new NotImplementedException();
            }
        }

        extension<TContext>(DbContextOptionsBuilder<TContext> optionsBuilder) where TContext : DbContext
        {
            public DbContextOptionsBuilder<TContext> UseEav(Action<EavOptionsBuilder>? action = null)
            {
                throw new NotImplementedException();
            }
        }
    }
}
