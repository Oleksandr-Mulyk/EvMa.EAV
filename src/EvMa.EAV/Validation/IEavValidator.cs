using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV.Validation
{
    public interface IEavValidator<TValue, TOptions>
    {
        public bool TryValidate(TValue value, TOptions options, [NotNullWhen(false)] out string? errorMessage);
    }
}