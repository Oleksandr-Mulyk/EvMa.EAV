namespace EvMa.EAV
{
    public class EavAttributeSet
    {
        public Guid Id { get; }

        public string Code { get; }

        public string DisplayName { get; }

        public string EntityTypeCode { get; }

        public IReadOnlyCollection<EavAttributeDefinition> Attributes { get; }
    }
}
