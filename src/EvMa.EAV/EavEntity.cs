using System.Dynamic;

namespace EvMa.EAV
{
    public abstract class EavEntity : DynamicObject
    {
        protected EavEntity()
        {
            throw new NotImplementedException();
        }

        public EavEntityState EavState
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public EavAttributeValues AttributeValues
        {
            get
            {
                throw new NotImplementedException();
            }
        }

        public override bool TryGetMember(GetMemberBinder binder, out object? result)
        {
            throw new NotImplementedException();
        }

        public override bool TrySetMember(SetMemberBinder binder, object? value)
        {
            throw new NotImplementedException();
        }

        public override IEnumerable<string> GetDynamicMemberNames()
        {
            throw new NotImplementedException();
        }
    }
}
