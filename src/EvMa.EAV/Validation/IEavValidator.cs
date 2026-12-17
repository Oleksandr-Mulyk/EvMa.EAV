namespace EvMa.EAV.Validation
{
    public interface IEavValidator<TValue, TOptions>
    {
        public EavValidationError? Validate(TValue value, TOptions options);
    }
}