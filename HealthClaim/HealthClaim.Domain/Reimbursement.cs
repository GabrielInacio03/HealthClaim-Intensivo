using HealthClaim.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace HealthClaim.Domain
{
    public sealed class Reimbursement
    {
        public Guid Id { get; private set; }
        public Guid BeneficiaryId { get; private set; }
        public Guid RequestKey { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public ReimbursementStatus Status { get; private set; }
        public long Version { get; private set; } = 1;
        private Reimbursement() { }
        public Reimbursement(Guid beneficiaryId, Guid requestKey,
            decimal amount, DateTime createdAtUtc)
        {
            if (beneficiaryId == Guid.Empty || requestKey == Guid.Empty ||
                amount <= 0 || amount > 1_000_000m ||
                decimal.Round(amount, 2) != amount)
                throw new DomainException("Solicitação inválida.");
            if (createdAtUtc.Kind != DateTimeKind.Utc)
                throw new DomainException("Data deve estar em UTC.");
            
            
            Id = Guid.NewGuid();
            BeneficiaryId = beneficiaryId;
            RequestKey = requestKey;
            Amount = amount;
            CreatedAtUtc = createdAtUtc;
            Status = ReimbursementStatus.Pending;
        }

        public void Approve() => Move(ReimbursementStatus.Pending,
       ReimbursementStatus.Approved);
        public void Reject() => Move(ReimbursementStatus.Pending,
            ReimbursementStatus.Rejected);
        public void StartProcessing() => Move(ReimbursementStatus.Approved,
            ReimbursementStatus.Processing);
        public void MarkPaid() => Move(ReimbursementStatus.Processing,
            ReimbursementStatus.Paid);
        private void Move(ReimbursementStatus from, ReimbursementStatus to)
        {
            if (Status != from)
                throw new DomainException("Transição de estado inválida.");
            Status = to;
            Version++;
        }
    }
}
