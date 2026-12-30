using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application.Interfaces
{
    public interface IOutbox
    {
        void Append(ApprovedEvent message);
    }
}
