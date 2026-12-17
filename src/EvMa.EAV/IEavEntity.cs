using System.Dynamic;

namespace EvMa.EAV
{
    public interface IEavEntity : IDynamicMetaObjectProvider
    {
        public EavEntityState EavState { get; }

        public EavAttributeValues AttributeValues { get; }
    }
}
