using System.Dynamic;

namespace EvMa.EAV
{
    public interface IEavEntity : IDynamicMetaObjectProvider
    {
        public static abstract string EavCode { get; }

        public EavEntityState EavState { get; }

        public EavAttributeValues AttributeValues { get; }
    }
}
