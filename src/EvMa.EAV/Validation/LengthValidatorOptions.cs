namespace EvMa.EAV.Validation
{
    public record LengthValidatorOptions
    {
        public required int MinLength { get; init; }

        public required int MaxLength { get; init; }
    }
}
