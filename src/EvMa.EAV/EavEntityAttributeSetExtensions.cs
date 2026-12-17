namespace EvMa.EAV
{
    /// <summary>
    /// Provides extension members for managing attribute sets assigned to EAV entities.
    /// </summary>
    public static class EavEntityAttributeSetExtensions
    {
        /// <param name="entity">The EAV entity whose attribute set assignments are accessed or modified.</param>
        extension(IEavEntity entity)
        {
            /// <summary>
            /// Determines whether the specified attribute set is assigned to the entity.
            /// </summary>
            /// <param name="attributeSetCode">The code of the attribute set.</param>
            /// <returns>
            /// <see langword="true"/> if the attribute set is assigned to the entity; otherwise, <see langword="false"/>.
            /// </returns>
            public bool HasAttributeSet(string attributeSetCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Assigns the attribute set with the specified code to the entity.
            /// </summary>
            /// <param name="attributeSetCode">The code of the attribute set to assign.</param>
            public void AssignAttributeSet(string attributeSetCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Assigns the specified attribute set to the entity.
            /// </summary>
            /// <param name="attributeSet">The attribute set to assign.</param>
            public void AssignAttributeSet(EavAttributeSet attributeSet)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Detaches the specified attribute set from the entity without deleting stored attribute values.
            /// </summary>
            /// <param name="attributeSetCode">The code of the attribute set to detach.</param>
            public void DetachAttributeSet(string attributeSetCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Removes the specified attribute set from the entity and deletes attribute values that become inaccessible.
            /// </summary>
            /// <param name="attributeSetCode">The code of the attribute set to remove.</param>
            public void RemoveAttributeSet(string attributeSetCode)
            {
                throw new NotImplementedException();
            }
        }
    }
}
