using System.Dynamic;
using System.Linq.Expressions;

namespace EvMa.EAV
{
    /// <summary>
    /// Represents the EAV state of an entity, including its available attributes, assigned attribute sets,
    /// and attribute values.
    /// </summary>
    public class EavEntityState
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EavEntityState"/> class for the specified entity.
        /// </summary>
        /// <param name="entity">The EAV entity associated with this state.</param>
        public EavEntityState(IEavEntity entity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the collection of attribute definitions available to the entity.
        /// </summary>
        public virtual IReadOnlyCollection<EavAttributeDefinition> Attributes { get; }

        /// <summary>
        /// Gets the collection of attribute sets assigned to the entity.
        /// </summary>
        public virtual IReadOnlyCollection<EavAttributeSet> AttributeSets { get; }

        /// <summary>
        /// Gets the accessor for the attribute values of the entity.
        /// </summary>
        public virtual EavAttributeValues AttributeValues { get; }

        /// <summary>
        /// Gets the dynamic meta-object responsible for binding dynamic operations on the associated entity.
        /// </summary>
        /// <param name="parameter">The expression representing the entity in the dynamic binding process.</param>
        /// <returns>The dynamic meta-object used to bind operations on the entity.</returns>
        public virtual DynamicMetaObject GetMetaObject(Expression parameter)
        {
            throw new NotImplementedException();
        }
    }
}
