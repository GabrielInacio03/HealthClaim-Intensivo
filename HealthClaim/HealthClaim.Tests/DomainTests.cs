using HealthClaim.Domain;
using HealthClaim.Domain.Enums;
using Xunit;

namespace HealthClaim.Tests
{
    public class DomainTests
    {
        [Fact]
        public void AmountMustBePositive()
        {
            Assert.Throws<DomainException>(() =>
                new Reimbursement(Guid.NewGuid(), Guid.NewGuid(), 0,
                    DateTime.UtcNow));
        }
        [Fact]
        public void ReserveAndRelease()
        {
            var b = new Beneficiary(Guid.NewGuid(), Guid.NewGuid(), 1000m);
            b.Reserve(300m);
            Assert.Equal(700m, b.AvailableLimit);
            Assert.Equal(2L, b.Version);
            b.Release(300m);
            Assert.Equal(1000m, b.AvailableLimit);
        }
        [Fact]
        public void CannotApproveTwiceOrPayEarly()
        {
            var c = new Reimbursement(Guid.NewGuid(), Guid.NewGuid(), 100m, DateTime.UtcNow);
            Assert.Throws<DomainException>(c.MarkPaid);
            c.Approve();
            Assert.Throws<DomainException>(c.Approve);
            c.StartProcessing();
            c.MarkPaid();
            Assert.Equal(ReimbursementStatus.Paid, c.Status);
        }
    }
}
