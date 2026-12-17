using Microsoft.EntityFrameworkCore;

namespace EvMa.EAV
{
    public static class EavDbContextExtensions
    {
        public static IReadOnlyCollection<EavEntityType> GetEavEntityTypes(this DbContext context)
        {
            throw new NotImplementedException();
        }

        public static EavCatalog Eav<TEntity>(this DbContext context) where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static EavCatalog Eav(this DbContext context, Type entityType)
        {
            throw new NotImplementedException();
        }
    }
}
