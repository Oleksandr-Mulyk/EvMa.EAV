using System.Text.Json;

namespace EvMa.EAV.Validation
{
    public class EavValidatorDefinition
    {
        public string Code { get; }

        public JsonElement Configuration { get; }

        public static EavValidatorDefinition Create<TOptions>(string code, TOptions options)
        {
            throw new NotImplementedException();
        }
    }
}
