using HealthClaim.Application.Interfaces;
using HealthClaim.Domain;
using HealthClaim.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application
{
    // Pagamento FICTÍCIO: recibo, estado e inbox no mesmo banco.
    public class ProcessPaymentt(
    IReimbursementRepository claims,
    IPaymentLedger ledger,
    IUnitOfWork uow)
    {
        public async Task ExecuteAsync(ApprovedEvent message,
       CancellationToken ct)
        {
            if (message.EventId == Guid.Empty ||
                message.ReimbursementId == Guid.Empty)
                throw new DomainException("Evento inválido.");

            if (await ledger.SeenAsync(message.EventId, ct)) return;

            var claim = await claims.GetAsync(message.ReimbursementId, ct)
                ?? throw new NotFoundException("Reembolso não encontrado.");

            if (claim.Status == ReimbursementStatus.Paid) return;

            if (claim.Status == ReimbursementStatus.Approved)
                claim.StartProcessing();

            claim.MarkPaid(); // exige Processing
            ledger.AddPayment(claim.Id, claim.Amount);
            ledger.RecordEvent(message.EventId);

            await uow.CommitAsync(ct);
        }
    }
}
