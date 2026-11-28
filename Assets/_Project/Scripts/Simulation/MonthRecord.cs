using System;
using UnityEngine;

namespace PresidentSimulator.Simulation
{
    [Serializable]
    public sealed class MonthRecord
    {
        [field: SerializeField] public int Month { get; set; }
        [field: SerializeField] public float Approval { get; set; }
        [field: SerializeField] public float Growth { get; set; }
        [field: SerializeField] public float Inflation { get; set; }
        [field: SerializeField] public float Unemployment { get; set; }
        [field: SerializeField] public double Treasury { get; set; }
        [field: SerializeField] public double Gdp { get; set; }
        [field: SerializeField] public float BudgetGap { get; set; }
        [field: SerializeField] public float TaxRate { get; set; }
    }
}
