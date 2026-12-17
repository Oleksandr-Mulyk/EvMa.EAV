namespace EvMa.EAV.Validation
{
    public record EavValidationError
    {
        public required string AttributeCode { get; init; }

        public required string ValidatorCode { get; init; }

        public required string Message { get; init; }
    }
}