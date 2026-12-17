namespace EvMa.EAV.Validation
{
    public record RangeValidatorOptions<T> where T : IComparable<T>
    {
        public required T Min { get; init; }

        public required T Max { get; init; }
    }
}
