using EvMa.EAV.Validation;

namespace EvMa.EAV
{
    /// <summary>
    /// Provides access to and management of attribute definitions and attribute sets for an EAV entity type.
    /// </summary>
    public class EavCatalog
    {
        /// <summary>
        /// Gets the EAV entity type associated with the catalog.
        /// </summary>
        public EavEntityType EntityType { get; }

        /// <summary>
        /// Gets a queryable collection of attribute definitions belonging to the entity type.
        /// </summary>
        public virtual IQueryable<EavAttributeDefinition> Attributes { get; }

        /// <summary>
        /// Gets a queryable collection of attribute sets belonging to the entity type.
        /// </summary>
        public virtual IQueryable<EavAttributeSet> AttributeSets { get; }

        /// <summary>
        /// Creates an attribute definition with the specified CLR value type.
        /// </summary>
        /// <typeparam name="T">The CLR type of the attribute value.</typeparam>
        /// <param name="code">The code used to identify the attribute.</param>
        /// <param name="displayName">The human-readable name of the attribute.</param>
        /// <param name="isNullable">Whether the attribute accepts <see langword="null"/> as a value.</param>
        /// <param name="defaultValue">The optional default value of the attribute.</param>
        /// <param name="validators">The validator definitions, or <see langword="null"/> to specify none.</param>
        /// <returns>The created attribute definition.</returns>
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

        /// <summary>
        /// Creates an attribute definition with a CLR value type specified at runtime.
        /// </summary>
        /// <param name="code">The code used to identify the attribute.</param>
        /// <param name="displayName">The human-readable name of the attribute.</param>
        /// <param name="valueType">The CLR type of the attribute value.</param>
        /// <param name="isNullable">Whether the attribute accepts <see langword="null"/> as a value.</param>
        /// <param name="defaultValue">The optional default value of the attribute.</param>
        /// <param name="validators">The validator definitions, or <see langword="null"/> to specify none.</param>
        /// <returns>The created attribute definition.</returns>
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

        /// <summary>
        /// Changes the display name of an attribute without changing its code.
        /// </summary>
        /// <param name="code">The code of the attribute to rename.</param>
        /// <param name="newDisplayName">The new human-readable name of the attribute.</param>
        public virtual void RenameAttribute(string code, string newDisplayName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Deletes the specified attribute definition from the catalog.
        /// </summary>
        /// <param name="code">The code of the attribute to delete.</param>
        public virtual void DeleteAttribute(string code)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates an attribute set for the entity type.
        /// </summary>
        /// <param name="code">The code used to identify the attribute set.</param>
        /// <param name="displayName">The human-readable name of the attribute set.</param>
        /// <returns>The created attribute set.</returns>
        public virtual EavAttributeSet CreateAttributeSet(string code, string displayName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Changes the display name of an attribute set without changing its code.
        /// </summary>
        /// <param name="code">The code of the attribute set to rename.</param>
        /// <param name="newDisplayName">The new human-readable name of the attribute set.</param>
        public virtual void RenameAttributeSet(string code, string newDisplayName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Deletes the specified attribute set from the catalog.
        /// </summary>
        /// <param name="code">The code of the attribute set to delete.</param>
        /// <param name="deleteInaccessibleValues">
        /// Whether to delete attribute values that become inaccessible as a result of deleting the attribute set.
        /// </param>
        public virtual void DeleteAttributeSet(string code, bool deleteInaccessibleValues = false)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Adds an existing attribute definition to the specified attribute set.
        /// </summary>
        /// <param name="attributeCode">The code of the attribute to add.</param>
        /// <param name="attributeSetCode">The code of the target attribute set.</param>
        public virtual void AddAttributeToSet(string attributeCode, string attributeSetCode)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Detaches an attribute from the specified attribute set without deleting its stored values.
        /// </summary>
        /// <param name="attributeCode">The code of the attribute to detach.</param>
        /// <param name="attributeSetCode">The code of the attribute set from which to detach the attribute.</param>
        public virtual void DetachAttributeFromSet(string attributeCode, string attributeSetCode)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes an attribute from the specified attribute set and deletes values that become inaccessible.
        /// </summary>
        /// <param name="attributeCode">The code of the attribute to remove.</param>
        /// <param name="attributeSetCode">The code of the attribute set from which to remove the attribute.</param>
        public virtual void RemoveAttributeFromSet(string attributeCode, string attributeSetCode)
        {
            throw new NotImplementedException();
        }
    }
}
