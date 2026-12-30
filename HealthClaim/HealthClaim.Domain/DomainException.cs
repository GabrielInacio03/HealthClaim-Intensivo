using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Domain
{
    public sealed class DomainException(string message) : Exception(message)
    {
    }
}
