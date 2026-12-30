using HealthClaim.Application;
using HealthClaim.Application.Interfaces;
using HealthClaim.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Tests
{
    public class ApplicationTests
    {
        [Fact]
        public async Task CreateReservesOnceForRepeatedKey()
        {
            var store = new FakeStore();
            var service = new ClaimService(store, store, store, store, store,
                TimeProvider.System);
            var request = new CreateClaimRequest(store.B.Id, 300m);
            var actor = new Actor(store.B.Id, false);
            var key = Guid.NewGuid();
            var first = await service.CreateAsync(request, key, actor, default);
            var second = await service.CreateAsync(request, key, actor, default);
            Assert.True(first.Created);
            Assert.False(second.Created);
            Assert.Equal(first.Claim.Id, second.Claim.Id);
            Assert.Equal(700m, store.B.AvailableLimit);
            Assert.Equal(1, store.Commits);
            await Assert.ThrowsAsync<ConflictException>(() =>
                service.CreateAsync(request with { Amount = 301m }, key, actor, default));
        }
        private sealed class FakeStore : IBeneficiaryRepository,
            IHealthPlanRepository, IReimbursementRepository, IOutbox, IUnitOfWork
        {
            private readonly HealthPlan plan =
                new(Guid.NewGuid(), 1000m);
            public Beneficiary B { get; }
            private readonly List<Reimbursement> claims = [];
            public int Commits { get; private set; }
            public FakeStore() => B = new(Guid.NewGuid(), plan.Id, 1000m);
            Task<HealthPlan?> IHealthPlanRepository.GetAsync(Guid id, CancellationToken ct)
                => Task.FromResult<HealthPlan?>(id == plan.Id ? plan : null);
            Task<Beneficiary?> IBeneficiaryRepository.GetAsync(Guid id, CancellationToken ct)
                => Task.FromResult<Beneficiary?>(id == B.Id ? B : null);
            Task<Reimbursement?> IReimbursementRepository.GetAsync(Guid id, CancellationToken ct)
                => Task.FromResult(claims.SingleOrDefault(x => x.Id == id));
            public Task<Reimbursement?> FindByKeyAsync(Guid id, Guid key, CancellationToken ct)
                => Task.FromResult(claims.SingleOrDefault(x =>
                    x.BeneficiaryId == id && x.RequestKey == key));
            public Task<IReadOnlyList<Reimbursement>> ListAsync(Guid id, CancellationToken ct)
                => Task.FromResult<IReadOnlyList<Reimbursement>>(
                    claims.Where(x => x.BeneficiaryId == id).ToList());
            public void Add(Reimbursement claim) => claims.Add(claim);
            public void Append(ApprovedEvent message) { }
            public Task CommitAsync(CancellationToken ct)
            {
                Commits++;
                return Task.CompletedTask;
            }
        }
    }
}
