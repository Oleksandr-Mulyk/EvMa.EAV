namespace EvMa.EAV
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class EavEntityAttribute(string code) : Attribute
    {
        public string Code { get; } = code;
    }
}
