using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application
{
    public sealed record ApprovedEvent(Guid EventId, Guid ReimbursementId,
    DateTime OccurredAtUtc)
    {
    }
}
