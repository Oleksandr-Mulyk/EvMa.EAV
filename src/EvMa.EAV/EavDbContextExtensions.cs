using Microsoft.EntityFrameworkCore;

namespace EvMa.EAV
{
    public static class EavDbContextExtensions
    {
        extension(DbContext context)
        {
            public IReadOnlyCollection<EavEntityType> GetEavEntityTypes()
            {
                throw new NotImplementedException();
            }

            public EavCatalog Eav<TEntity>() where TEntity : class, IEavEntity
            {
                throw new NotImplementedException();
            }

            public EavCatalog Eav(Type entityType)
            {
                throw new NotImplementedException();
            }
        }
    }
}
