using EvMa.EAV.Validation;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvMa.EAV
{
    public class EavOptionsBuilder
    {
        public virtual EavOptionsBuilder UseTypes(IEnumerable<Type> types)
        {
            throw new NotImplementedException();
        }

        public virtual EavOptionsBuilder AddType<T>()
        {
            throw new NotImplementedException();
        }

        public virtual EavOptionsBuilder AddType(Type type)
        {
            throw new NotImplementedException();
        }

        public virtual EavOptionsBuilder RegisterType<T>(string typeName, Action<PropertyBuilder<T>>? action = null)
        {
            throw new NotImplementedException();
        }

        public virtual EavOptionsBuilder RegisterValidator<TValue, TOptions, TValidator>(string typeName)
           where TValidator : IEavValidator<TValue, TOptions>
        {
            throw new NotImplementedException();
        }
    }
}
