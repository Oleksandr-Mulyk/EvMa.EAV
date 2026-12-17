using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV
{
    public static class EavEntityAttributeExtensions
    {
        extension(IEavEntity entity)
        {
            public bool HasAttribute(string attributeCode)
            {
                throw new NotImplementedException();
            }

            public bool IsAttributeValueSet(string attributeCode)
            {
                throw new NotImplementedException();
            }

            public T GetAttributeValue<T>(string attributeCode)
            {
                throw new NotImplementedException();
            }

            public bool TryGetAttributeValue<T>(
                string attributeCode,
                [MaybeNullWhen(false)] out T value
                )
            {
                throw new NotImplementedException();
            }

            public object? GetAttributeValue(string attributeCode)
            {
                throw new NotImplementedException();
            }

            public bool TryGetAttributeValue(
                string attributeCode,
                out object? value
                )
            {
                throw new NotImplementedException();
            }

            public void SetAttributeValue<T>(string attributeCode, T value)
            {
                throw new NotImplementedException();
            }

            public void SetAttributeValue(string attributeCode, object? value)
            {
                throw new NotImplementedException();
            }

            public void ResetAttributeValue(string attributeCode)
            {
                throw new NotImplementedException();
            }
        }
    }
}
