namespace EvMa.EAV
{
    public readonly struct EavDefaultValue
    {
        public bool IsDefined { get; }

        public object? Value { get; }

        public static EavDefaultValue None { get; }

        public static EavDefaultValue From<T>(T value)
        {
            throw new NotImplementedException();
        }
    }
}
