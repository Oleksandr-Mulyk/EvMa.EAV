using EvMa.EAV.Validation;

namespace EvMa.EAV
{
    public class EavCatalog
    {
//        EntityType : EavEntityType { get; }
//│   ├── Attributes : IQueryable<EavAttributeDefinition> { get; }
//        [virtual]
//│   ├── AttributeSets : IQueryable<EavAttributeSet> { get; }
//        [virtual]
//│   ├── CreateAttribute<T>(string, string, bool, EavDefaultValue, IEnumerable<EavValidatorDefinition>?) : EavAttributeDefinition[virtual]
//│   ├── CreateAttribute(string, string, Type, bool, EavDefaultValue, IEnumerable<EavValidatorDefinition>?) : EavAttributeDefinition[virtual]
//│   ├── RenameAttribute(string, string) : void [virtual]
//│   ├── DeleteAttribute(string) : void [virtual]
//│   ├── CreateAttributeSet(string, string) : EavAttributeSet[virtual]
//│   ├── RenameAttributeSet(string, string) : void [virtual]
//│   ├── DeleteAttributeSet(string, bool) : void [virtual]
//│   ├── AddAttributeToSet(string, string) : void [virtual]
//│   ├── DetachAttributeFromSet(string, string) : void [virtual]
//│   └── RemoveAttributeFromSet(string, string) : void [virtual]

        public EavEntityType EntityType { get; }

        public virtual IQueryable<EavAttributeDefinition> Attributes { get; }

        public virtual IQueryable<EavAttributeSet> AttributeSets { get; }

        public virtual EavAttributeDefinition CreateAttribute<T>(
            string code,
            string displayName,
            bool isRequired,
            EavDefaultValue defaultValue,
            IEnumerable<EavValidatorDefinition>? validators = null
            )
        {
            throw new NotImplementedException();
        }

        public virtual EavAttributeDefinition CreateAttribute(
            string code,
            string displayName,
            Type valueType,
            bool isRequired,
            EavDefaultValue defaultValue,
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

        public virtual void DeleteAttributeSet(string code, bool deleteAttributes = false)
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
