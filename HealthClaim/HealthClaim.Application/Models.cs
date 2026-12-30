using HealthClaim.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Application
{
    public sealed record Actor(Guid? BeneficiaryId, bool IsAnalyst);
    public sealed record CreateClaimRequest(Guid BeneficiaryId, decimal Amount);
    public sealed record ClaimResponse(Guid Id, Guid BeneficiaryId,
        decimal Amount, string Status, DateTime CreatedAtUtc)
    {
        public static ClaimResponse From(Reimbursement c) => new(
            c.Id, c.BeneficiaryId, c.Amount, c.Status.ToString(),
            DateTime.SpecifyKind(c.CreatedAtUtc, DateTimeKind.Utc));
    }
    public sealed record CreateResult(ClaimResponse Claim, bool Created);
    public sealed class NotFoundException(string message) : Exception(message) { }
    public sealed class ForbiddenException() : Exception("Acesso negado.") { }
    public sealed class ConflictException(string message, Exception? inner = null)
        : Exception(message, inner)
    {
    }
}