using System.Dynamic;
using System.Linq.Expressions;

namespace EvMa.EAV
{
    public class EavEntityState
    {
        public EavEntityState(IEavEntity entity)
        {
            throw new NotImplementedException();
        }

        public virtual IReadOnlyCollection<EavAttributeDefinition> Attributes { get; }

        public virtual IReadOnlyCollection<EavAttributeSet> AttributeSets { get; }

        public virtual EavAttributeValues AttributeValues { get; }

        public virtual DynamicMetaObject GetMetaObject(Expression parameter)
        {
            throw new NotImplementedException();
        }
    }
}
