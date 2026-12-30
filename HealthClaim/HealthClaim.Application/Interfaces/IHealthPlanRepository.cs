using HealthClaim.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application.Interfaces
{
    public interface IHealthPlanRepository
    {
        Task<HealthPlan?> GetAsync(Guid id, CancellationToken ct);
    }
}
