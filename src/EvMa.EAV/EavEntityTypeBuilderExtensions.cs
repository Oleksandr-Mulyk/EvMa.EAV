using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvMa.EAV
{
    public static class EavEntityTypeBuilderExtensions
    {
        extension<TEntity>(EntityTypeBuilder<TEntity> entityTypeBuilder) where TEntity : class, IEavEntity
        {
            public EavEntityTypeBuilder<TEntity> UseEav()
            {
                throw new NotImplementedException();
            }

            public EavEntityTypeBuilder<TEntity> UseEav(IEnumerable<Type> types)
            {
                throw new NotImplementedException();
            }
        }
    }
}
