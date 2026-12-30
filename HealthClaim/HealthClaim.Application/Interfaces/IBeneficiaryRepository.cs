using HealthClaim.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application.Interfaces
{
    public interface IBeneficiaryRepository
    {
        Task<Beneficiary?> GetAsync(Guid id, CancellationToken ct);
    }
}
