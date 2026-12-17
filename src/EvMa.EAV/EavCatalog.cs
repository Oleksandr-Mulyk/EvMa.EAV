using EvMa.EAV.Validation;

namespace EvMa.EAV
{
    public class EavCatalog
    {
        public EavEntityType EntityType { get; }

        public virtual IQueryable<EavAttributeDefinition> Attributes { get; }

        public virtual IQueryable<EavAttributeSet> AttributeSets { get; }

        public virtual EavAttributeDefinition CreateAttribute<T>(
            string code,
            string displayName,
            bool isNullable,
            OptionalValue<T> defaultValue = default,
            IEnumerable<EavValidatorDefinition>? validators = null
            )
        {
            throw new NotImplementedException();
        }

        public virtual EavAttributeDefinition CreateAttribute(
            string code,
            string displayName,
            Type valueType,
            bool isNullable,
            OptionalValue<object?> defaultValue = default,
            IEnumerable<EavValidatorDefinition>? validators = null
            )
        {
            throw new NotImplementedException();
        }

        public virtual void RenameAttribute(string code, string newDisplayName)
        {
            throw new NotImplementedException();
        }

        public virtual void DeleteAttribute(string code)
        {
            throw new NotImplementedException();
        }

        public virtual EavAttributeSet CreateAttributeSet(string code, string displayName)
        {
            throw new NotImplementedException();
        }

        public virtual void RenameAttributeSet(string code, string newDisplayName)
        {
            throw new NotImplementedException();
        }

        public virtual void DeleteAttributeSet(string code, bool deleteInaccessibleValues = false)
        {
            throw new NotImplementedException();
        }

        public virtual void AddAttributeToSet(string attributeCode, string attributeSetCode)
        {
            throw new NotImplementedException();
        }

        public virtual void DetachAttributeFromSet(string attributeCode, string attributeSetCode)
        {
            throw new NotImplementedException();
        }

        public virtual void RemoveAttributeFromSet(string attributeCode, string attributeSetCode)
        {
            throw new NotImplementedException();
        }
    }
}
