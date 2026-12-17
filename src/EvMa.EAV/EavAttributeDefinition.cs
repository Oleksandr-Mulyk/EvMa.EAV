using EvMa.EAV.Validation;

namespace EvMa.EAV
{
    public class EavAttributeDefinition
    {
        public Guid Id { get; }

        public string Code { get; }

        public string DisplayName { get; }

        public string EntityTypeCode { get; }

        public string DataTypeCode { get; }

        public Type ValueType { get; }

        public bool IsNullable { get; }

        public EavDefaultValue DefaultValue { get; }

        public IReadOnlyCollection<EavValidatorDefinition> Validators { get; }
    }
}
