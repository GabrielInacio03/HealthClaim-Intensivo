using HealthClaim.Application.Interfaces;
using HealthClaim.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application
{
    public sealed class ClaimService(IBeneficiaryRepository beneficiaries,
    IHealthPlanRepository plans,
    IReimbursementRepository claims,
    IOutbox outbox,
    IUnitOfWork uow,
    TimeProvider clock)
    {
        public async Task<CreateResult> CreateAsync(CreateClaimRequest request,
       Guid key, Actor actor, CancellationToken ct)
        {
            RequireOwner(actor, request.BeneficiaryId);
            if (key == Guid.Empty || request.Amount <= 0 ||
                decimal.Round(request.Amount, 2) != request.Amount)
                throw new DomainException("Chave ou valor inválido.");
            var existing = await claims.FindByKeyAsync(
                request.BeneficiaryId, key, ct);
            if (existing is not null)
            {
                if (existing.Amount != request.Amount)
                    throw new ConflictException("Chave já usada com outro valor.");
                return new(ClaimResponse.From(existing), false);
            }

            var b = await beneficiaries.GetAsync(request.BeneficiaryId, ct)
           ?? throw new NotFoundException("Beneficiário não encontrado.");
            var plan = await plans.GetAsync(b.HealthPlanId, ct)
                ?? throw new NotFoundException("Plano não encontrado.");
            plan.ValidateAmount(request.Amount);
            var claim = new Reimbursement(b.Id, key, request.Amount,
                clock.GetUtcNow().UtcDateTime);
            b.Reserve(claim.Amount);
            claims.Add(claim);
            await uow.CommitAsync(ct);
            return new(ClaimResponse.From(claim), true);
        }
        public async Task<ClaimResponse> GetAsync(Guid id, Actor actor,
        CancellationToken ct)
        {
            var claim = await FindAsync(id, ct);
            RequireOwnerOrAnalyst(actor, claim.BeneficiaryId);
            return ClaimResponse.From(claim);
        }
        public async Task<IReadOnlyList<ClaimResponse>> ListAsync(Guid id,
        Actor actor, CancellationToken ct)
        {
            RequireOwnerOrAnalyst(actor, id);
            var list = await claims.ListAsync(id, ct);
            return list.Select(ClaimResponse.From).ToList();
        }
        public async Task<ClaimResponse> ApproveAsync(Guid id, Actor actor,
        CancellationToken ct)
        {
            RequireAnalyst(actor);
            var claim = await FindAsync(id, ct);
            claim.Approve();
            outbox.Append(new ApprovedEvent(Guid.NewGuid(), claim.Id,
                clock.GetUtcNow().UtcDateTime));
            await uow.CommitAsync(ct);
            return ClaimResponse.From(claim);
        }
        public async Task<ClaimResponse> RejectAsync(Guid id, Actor actor,
       CancellationToken ct)
        {
            RequireAnalyst(actor);
            var claim = await FindAsync(id, ct);
            var b = await beneficiaries.GetAsync(claim.BeneficiaryId, ct)
                ?? throw new NotFoundException("Beneficiário não encontrado.");
            claim.Reject();
            b.Release(claim.Amount);
            await uow.CommitAsync(ct);
            return ClaimResponse.From(claim);
        }
        private async Task<Reimbursement> FindAsync(Guid id, CancellationToken ct)
       => await claims.GetAsync(id, ct)
           ?? throw new NotFoundException("Reembolso não encontrado.");
        private static void RequireOwner(Actor actor, Guid id)
        {
            if (actor.BeneficiaryId != id) throw new ForbiddenException();
        }
        private static void RequireOwnerOrAnalyst(Actor actor, Guid id)
        {
            if (!actor.IsAnalyst) RequireOwner(actor, id);
        }
        private static void RequireAnalyst(Actor actor)
        {
            if (!actor.IsAnalyst) throw new ForbiddenException();
        }
    }
}
