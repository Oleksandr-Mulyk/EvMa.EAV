namespace EvMa.EAV
{
    public readonly struct OptionalValue<T>
    {
        public bool IsDefined { get; }

        public T Value => throw new NotImplementedException();

        public static OptionalValue<T> None => default;

        public static OptionalValue<T> From(T value)
        {
            throw new NotImplementedException();
        }

        public static implicit operator OptionalValue<T>(T value)
        {
            throw new NotImplementedException();
        }
    }
}
