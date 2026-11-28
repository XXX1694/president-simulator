using System;
using UnityEngine;

namespace PresidentSimulator.Simulation
{
    [Serializable]
    public sealed class MonthChange
    {
        [field: SerializeField] public int Month { get; set; } = GameState.Never;
        [field: SerializeField] public double Treasury { get; set; }
        [field: SerializeField] public double Gdp { get; set; }
        [field: SerializeField] public float Growth { get; set; }
        [field: SerializeField] public float Inflation { get; set; }
        [field: SerializeField] public float Unemployment { get; set; }
        [field: SerializeField] public float Approval { get; set; }
        [field: SerializeField] public float Army { get; set; }

        public static MonthChange Start(GameState state)
        {
            return new MonthChange
            {
                Treasury = state.Treasury,
                Gdp = state.Gdp,
                Growth = state.LastAnnualGrowth,
                Inflation = state.Inflation,
                Unemployment = state.Unemployment,
                Approval = state.Approval,
                Army = state.Army
            };
        }

        public void Finish(GameState state)
        {
            Month = state.Month;
            Treasury = state.Treasury - Treasury;
            Gdp = state.Gdp - Gdp;
            Growth = state.LastAnnualGrowth - Growth;
            Inflation = state.Inflation - Inflation;
            Unemployment = state.Unemployment - Unemployment;
            Approval = state.Approval - Approval;
            Army = state.Army - Army;
        }
    }
}
