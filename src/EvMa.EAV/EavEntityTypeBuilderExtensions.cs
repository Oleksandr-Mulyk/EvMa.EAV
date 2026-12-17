using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvMa.EAV
{
    public static class EavEntityTypeBuilderExtensions
    {
        public static EavEntityTypeBuilder<TEntity> UseEav<TEntity>(this EntityTypeBuilder<TEntity> entityTypeBuilder)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static EavEntityTypeBuilder<TEntity> UseEav<TEntity>(this EntityTypeBuilder<TEntity> entityTypeBuilder, IEnumerable<Type> types)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }
    }
}
