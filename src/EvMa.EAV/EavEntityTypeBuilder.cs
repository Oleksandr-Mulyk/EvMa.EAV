namespace EvMa.EAV
{
    public class EavEntityTypeBuilder<TEntity> where TEntity : class, IEavEntity
    {
        public virtual EavEntityTypeBuilder<TEntity> AddType<T>()
        {
            throw new NotImplementedException();
        }

        public virtual EavEntityTypeBuilder<TEntity> AddType(Type type)
        {
            throw new NotImplementedException();
        }
    }
}
