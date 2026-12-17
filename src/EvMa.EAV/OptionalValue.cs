using System.Diagnostics.CodeAnalysis;

namespace EvMa.EAV
{
    public readonly record struct OptionalValue<T>
    {
        public OptionalValue(T value)
        {
            throw new NotImplementedException();
        }

        public bool IsDefined { get; }

        public T Value => throw new NotImplementedException();

        public static OptionalValue<T> None => default;

        public static OptionalValue<T> From(T value)
        {
            throw new NotImplementedException();
        }

        public bool TryGetValue([MaybeNullWhen(false)] out T value)
        {
            throw new NotImplementedException();
        }

        public T GetValueOrDefault(T defaultValue)
        {
            throw new NotImplementedException();
        }

        public static implicit operator OptionalValue<T>(T value)
        {
            throw new NotImplementedException();
        }

        public static explicit operator T(OptionalValue<T> value)
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}