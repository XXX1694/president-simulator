using System;
using UnityEngine;

namespace PresidentSimulator.Simulation
{
    [Serializable]
    public sealed class Policy
    {
        private const int SectorCount = 3;
        private const float EqualShare = 1f / SectorCount;
        private const float MaxWeight = 1f;

        [field: SerializeField] public float TaxRate { get; set; }
        [field: SerializeField] public float SpendingRate { get; set; }
        [field: SerializeField] public float EconomyWeight { get; set; } = MaxWeight;
        [field: SerializeField] public float SocialWeight { get; set; } = MaxWeight;
        [field: SerializeField] public float DefenseWeight { get; set; } = MaxWeight;

        public float EconomyShare => ShareOf(EconomyWeight);
        public float SocialShare => ShareOf(SocialWeight);
        public float DefenseShare => ShareOf(DefenseWeight);

        public float EconomySpending => SpendingRate * EconomyShare;
        public float SocialSpending => SpendingRate * SocialShare;
        public float DefenseSpending => SpendingRate * DefenseShare;

        private float TotalWeight => EconomyWeight + SocialWeight + DefenseWeight;

        public void Sanitize(BalanceConfig config)
        {
            TaxRate = Mathf.Clamp(TaxRate, config.MinTaxRate, config.MaxTaxRate);
            SpendingRate = Mathf.Clamp(SpendingRate, config.MinSpendingRate, config.MaxSpendingRate);
            EconomyWeight = Mathf.Clamp(EconomyWeight, 0f, MaxWeight);
            SocialWeight = Mathf.Clamp(SocialWeight, 0f, MaxWeight);
            DefenseWeight = Mathf.Clamp(DefenseWeight, 0f, MaxWeight);
        }

        public Policy Clone() => (Policy)MemberwiseClone();

        private float ShareOf(float weight) => TotalWeight <= 0f ? EqualShare : weight / TotalWeight;
    }
}
