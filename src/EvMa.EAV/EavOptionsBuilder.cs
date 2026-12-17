using EvMa.EAV.Validation;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EvMa.EAV
{
    /// <summary>
    /// Provides a fluent API for configuring EAV options, supported attribute value types, and validators.
    /// </summary>
    public class EavOptionsBuilder
    {
        /// <summary>
        /// Replaces the global set of supported attribute value types with the specified CLR types.
        /// </summary>
        /// <param name="types">The CLR types to support.</param>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        public virtual EavOptionsBuilder UseTypes(IEnumerable<Type> types)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Adds the specified CLR type to the global set of supported attribute value types.
        /// </summary>
        /// <typeparam name="T">The CLR type to add.</typeparam>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        /// <remarks>
        /// If the specified type is already supported, the set of supported types remains unchanged.
        /// </remarks>
        public virtual EavOptionsBuilder AddType<T>()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Adds the specified CLR type to the global set of supported attribute value types.
        /// </summary>
        /// <param name="type">The CLR type to add.</param>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        /// <remarks>
        /// If the specified type is already supported, the set of supported types remains unchanged.
        /// </remarks>
        public virtual EavOptionsBuilder AddType(Type type)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Registers a CLR type for use as an EAV attribute value type.
        /// </summary>
        /// <typeparam name="T">The CLR type to register.</typeparam>
        /// <param name="action">
        /// An optional action used to configure the EF Core property mapping for the registered type.
        /// </param>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        public virtual EavOptionsBuilder RegisterType<T>(Action<PropertyBuilder<T>>? action = null)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Registers an EAV validator for the specified attribute value type.
        /// </summary>
        /// <typeparam name="TValue">The type of the attribute value to validate.</typeparam>
        /// <typeparam name="TOptions">The type of the validator configuration options.</typeparam>
        /// <typeparam name="TValidator">The type of the validator to register.</typeparam>
        /// <param name="code">The code used to identify the registered validator.</param>
        /// <returns>The same builder instance so that additional configuration can be chained.</returns>
        /// <remarks>
        /// A registered validator is uniquely identified by its code and attribute value type.
        /// Codes beginning with the <c>Eav.</c> prefix are reserved for built-in EAV validators.
        /// </remarks>
        public virtual EavOptionsBuilder RegisterValidator<TValue, TOptions, TValidator>(string code)
           where TValidator : IEavValidator<TValue, TOptions>
        {
            throw new NotImplementedException();
        }
    }
}
