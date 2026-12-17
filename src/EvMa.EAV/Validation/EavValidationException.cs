using System;
using System.Collections.Generic;
using System.Text;

namespace EvMa.EAV.Validation
{
    public class EavValidationException : Exception
    {
        public EavValidationException(IReadOnlyList<EavValidationError> errors)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<EavValidationError> Errors { get; }
    }
}
