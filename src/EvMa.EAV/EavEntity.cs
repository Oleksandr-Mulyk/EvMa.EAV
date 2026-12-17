using System.Dynamic;

namespace EvMa.EAV
{
    /// <summary>
    /// Provides a base class for EAV entities with support for dynamic access to attribute values.
    /// </summary>
    /// <seealso cref="IEavEntity"/>
    public abstract class EavEntity : DynamicObject, IEavEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EavEntity"/> class.
        /// </summary>
        protected EavEntity()
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public virtual string EavCode => throw new NotImplementedException();

        /// <inheritdoc/>
        public virtual EavEntityState EavState { get; }

        /// <inheritdoc/>
        public virtual EavAttributeValues AttributeValues { get; }

        /// <inheritdoc/>
        public override bool TryGetMember(GetMemberBinder binder, out object? result)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public override bool TrySetMember(SetMemberBinder binder, object? value)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetDynamicMemberNames()
        {
            throw new NotImplementedException();
        }
    }
}
