using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV
{
    /// <summary>
    /// Provides extension members for accessing and modifying EAV attribute values.
    /// </summary>
    public static class EavEntityAttributeExtensions
    {
        /// <param name="entity">The EAV entity whose attributes are accessed or modified.</param>
        extension(IEavEntity entity)
        {
            /// <summary>
            /// Determines whether the specified attribute is available to the entity.
            /// </summary>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <returns>
            /// <see langword="true"/> if the attribute is available to the entity; otherwise, <see langword="false"/>.
            /// </returns>
            public bool HasAttribute(string attributeCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Determines whether the specified attribute has an explicitly assigned value.
            /// </summary>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <returns>
            /// <see langword="true"/> if the attribute has an explicitly assigned value; otherwise,
            /// <see langword="false"/>.
            /// </returns>
            /// <remarks>
            /// An explicitly assigned <see langword="null"/> value is considered set.
            /// An attribute with only a default value is not considered set.
            /// </remarks>
            public bool IsAttributeValueSet(string attributeCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Gets the value of the specified attribute as the requested type.
            /// </summary>
            /// <typeparam name="T">The requested type of the attribute value.</typeparam>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <returns>The explicitly assigned value or, if no value is set, the defined default value.</returns>
            public T GetAttributeValue<T>(string attributeCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Attempts to get the value of the specified attribute as the requested type.
            /// </summary>
            /// <typeparam name="T">The requested type of the attribute value.</typeparam>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <param name="value">
            /// When this method returns, contains the explicitly assigned value or the defined default value
            /// if the operation succeeds; otherwise, the default value of <typeparamref name="T"/>.
            /// </param>
            /// <returns>
            /// <see langword="true"/> if the attribute is available, has an explicitly assigned or default value,
            /// and the value is compatible with <typeparamref name="T"/>; otherwise, <see langword="false"/>.
            /// </returns>
            public bool TryGetAttributeValue<T>(string attributeCode, [MaybeNullWhen(false)] out T value)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Gets the value of the specified attribute.
            /// </summary>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <returns>The explicitly assigned value or, if no value is set, the defined default value.</returns>
            public object? GetAttributeValue(string attributeCode)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Attempts to get the value of the specified attribute.
            /// </summary>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <param name="value">
            /// When this method returns, contains the explicitly assigned value or the defined default value
            /// if the operation succeeds; otherwise, <see langword="null"/>.
            /// </param>
            /// <returns>
            /// <see langword="true"/> if the attribute is available and has an explicitly assigned or default value;
            /// otherwise, <see langword="false"/>.
            /// </returns>
            /// <remarks>
            /// A successful operation may return a <see langword="null"/> value.
            /// </remarks>
            public bool TryGetAttributeValue(string attributeCode, out object? value)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Explicitly assigns a value to the specified attribute.
            /// </summary>
            /// <typeparam name="T">The type of the value to assign.</typeparam>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <param name="value">The value to assign to the attribute.</param>
            public void SetAttributeValue<T>(string attributeCode, T value)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Explicitly assigns a value to the specified attribute.
            /// </summary>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <param name="value">The value to assign, which may be <see langword="null"/> for a nullable attribute.</param>
            public void SetAttributeValue(string attributeCode, object? value)
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Clears the explicitly assigned value of the specified attribute.
            /// </summary>
            /// <param name="attributeCode">The code of the attribute.</param>
            /// <remarks>
            /// After resetting, the attribute uses its defined default value, if one exists.
            /// The attribute is no longer considered to have an explicitly assigned value.
            /// </remarks>
            public void ResetAttributeValue(string attributeCode)
            {
                throw new NotImplementedException();
            }
        }
    }
}
