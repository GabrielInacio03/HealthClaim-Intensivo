using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application.Interfaces
{
    public interface IPaymentLedger
    {
        Task<bool> SeenAsync(Guid eventId, CancellationToken ct);
        void AddPayment(Guid reimbursementId, decimal amount);
        void RecordEvent(Guid eventId);
    }
}
