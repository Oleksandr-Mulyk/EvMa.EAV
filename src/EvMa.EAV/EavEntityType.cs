namespace EvMa.EAV
{
    public class EavEntityType
    {
        public string Code { get; }

        public Type ClrType { get; }

        public IReadOnlyCollection<Type> SupportedTypes { get; }
    }
}
