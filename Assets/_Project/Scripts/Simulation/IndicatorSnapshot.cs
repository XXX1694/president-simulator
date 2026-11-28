using System;
using UnityEngine;

namespace PresidentSimulator.Simulation
{
    [Serializable]
    public sealed class IndicatorSnapshot
    {
        [field: SerializeField] public int Month { get; set; } = GameState.Never;
        [field: SerializeField] public double Treasury { get; set; }
        [field: SerializeField] public double Gdp { get; set; }
        [field: SerializeField] public float Growth { get; set; }
        [field: SerializeField] public float Inflation { get; set; }
        [field: SerializeField] public float Unemployment { get; set; }
        [field: SerializeField] public float Approval { get; set; }
        [field: SerializeField] public float Army { get; set; }

        public static IndicatorSnapshot BeforeTurn(GameState state)
        {
            return new IndicatorSnapshot
            {
                Month = state.Month + 1,
                Treasury = state.Treasury,
                Gdp = state.Gdp,
                Growth = state.LastAnnualGrowth,
                Inflation = state.Inflation,
                Unemployment = state.Unemployment,
                Approval = state.Approval,
                Army = state.Army
            };
        }
    }
}
