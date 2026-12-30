using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Domain
{
    public sealed class HealthPlan
    {
        private HealthPlan() {} // EF Core
        public Guid Id { get; set; }
        public decimal MaxPerClaim { get; set; }
        public bool Active { get; set; }
        public HealthPlan(Guid id, decimal maxPerClaim)
        {
            if(id == Guid.Empty || maxPerClaim <= 0 ||
                maxPerClaim > 1_000_000m || decimal.Round(maxPerClaim, 2) != maxPerClaim)
            {
                throw new DomainException("Plano Inválido");
            }
            this.Id = id;
            this.MaxPerClaim = maxPerClaim;
            this.Active = true;
        }
        public void ValidateAmount(decimal amount)
        {
            if (!Active || amount <= 0 || amount > this.MaxPerClaim || decimal.Round(amount, 2) != amount)
            {
                throw new DomainException("Valor Inválido, fora da cobertura.");
            }
        }
    }
}
