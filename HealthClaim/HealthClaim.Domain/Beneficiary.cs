using System;
using System.Collections.Generic;
using System.Text;

namespace HealthClaim.Domain
{
    public class Beneficiary
    {
        public Guid Id { get; private set; }
        public Guid HealthPlanId { get; private set; }
        public bool Active { get; private set; }
        public decimal AvailableLimit { get; private set; }
        public long Version { get; private set; } = 1; //valor default para EF Core

        public Beneficiary() { }
        public Beneficiary(Guid id, Guid healthPlanId, decimal availableLimit)
        {
            if (id == Guid.Empty || healthPlanId == Guid.Empty || availableLimit <= 0 ||
                availableLimit > 1_000_000m || decimal.Round(availableLimit, 2) != availableLimit)
            {
                throw new DomainException("Beneficiário Inválido");
            }
            this.Id = id;
            this.HealthPlanId = healthPlanId;
            this.AvailableLimit = availableLimit;
            this.Active = true;
        }
        public void Reserve(decimal amount)
        {
            ValidateMoney(amount);
            if (!Active || amount > this.AvailableLimit )
            {
                throw new DomainException("Valor Inválido, fora do limite disponível.");
            }
            this.AvailableLimit -= amount;
            Version++;
        }
        public void Release(decimal amount)
        {
            ValidateMoney(amount);
            // Só chamado após rejeição válida, dentro da mesma transação.
            AvailableLimit += amount;
            Version++;
        }
        private static void ValidateMoney(decimal amount)
        {
            if (amount <= 0 || decimal.Round(amount, 2) != amount)
                throw new DomainException("Valor monetário inválido.");
        }
    }
}
