namespace EvMa.EAV.Validation
{
    public record LengthValidatorOptions
    {
        public int? MinLength { get; init; }

        public int? MaxLength { get; init; }
    }
}
