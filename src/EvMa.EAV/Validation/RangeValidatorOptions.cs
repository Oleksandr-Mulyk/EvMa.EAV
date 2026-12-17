namespace EvMa.EAV.Validation
{
    public record RangeValidatorOptions<T> where T : IComparable<T>
    {
        public OptionalValue<T> Min { get; init; }

        public OptionalValue<T> Max { get; init; }
    }
}
