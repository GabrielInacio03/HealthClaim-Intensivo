using HealthClaim.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application.Interfaces
{
    public interface IReimbursementRepository
    {
        Task<Reimbursement?> GetAsync(Guid id, CancellationToken ct);
        Task<Reimbursement?> FindByKeyAsync(Guid beneficiaryId,
            Guid key, CancellationToken ct);
        Task<IReadOnlyList<Reimbursement>> ListAsync(Guid beneficiaryId,
            CancellationToken ct);
        void Add(Reimbursement claim);
    }
}
