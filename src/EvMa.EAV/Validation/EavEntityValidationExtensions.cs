namespace EvMa.EAV.Validation
{
    public static class EavEntityValidationExtensions
    {
        extension(IEavEntity entity)
        {
            public IReadOnlyList<EavValidationError> ValidateAttribute(string attributeCode)
            {
                throw new NotImplementedException();
            }

            public IReadOnlyList<EavValidationError> ValidateAttributes()
            {
                throw new NotImplementedException();
            }
        }
    }
}
