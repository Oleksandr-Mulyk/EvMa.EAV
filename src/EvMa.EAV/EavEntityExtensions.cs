using EvMa.EAV.Validation;

namespace EvMa.EAV
{
    public static class EavEntityExtensions
    {
        public static bool HasAttribute<TEntity>(this TEntity entity, string attributeCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static bool IsAttributeSet<TEntity>(this TEntity entity, string attributeSetCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static T GetAttributeValue<TEntity, T>(this TEntity entity, string attributeCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static T? GetAttributeValueOrNull<TEntity, T>(this TEntity entity, string attributeCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static void SetAttributeValue<TEntity, T>(this TEntity entity, string attributeCode, T value)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static void UnsetAttributeValue<TEntity>(this TEntity entity, string attributeCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static void AssignAttributeSet<TEntity>(this TEntity entity, string attributeSetCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static void AssignAttributeSet<TEntity>(this TEntity entity, EavAttributeSet attributeSet)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static void DetachAttributeSet<TEntity>(this TEntity entity, string attributeSetCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static void RemoveAttributeSet<TEntity>(this TEntity entity, string attributeSetCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static IReadOnlyList<EavValidationError> ValidateAttribute<TEntity>(this TEntity entity, string attributeCode)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }

        public static IReadOnlyList<EavValidationError> ValidateAttributes<TEntity>(this TEntity entity)
            where TEntity : class, IEavEntity
        {
            throw new NotImplementedException();
        }
    }
}
