using System.Dynamic;

namespace EvMa.EAV
{
    public interface IEavEntity : IDynamicMetaObjectProvider
    {
        public string EavCode { get; }

        public EavEntityState EavState { get; }

        public EavAttributeValues AttributeValues { get; }
    }
}
