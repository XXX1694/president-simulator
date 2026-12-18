using System;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Globe
{
    public readonly struct ArmyLook : IEquatable<ArmyLook>
    {
        public ArmyLook(string playerId, int vehicles, int patrols, bool airDefense, bool drones, string deployedId, bool parade)
        {
            PlayerId = playerId ?? string.Empty;
            Vehicles = vehicles;
            Patrols = patrols;
            AirDefense = airDefense;
            Drones = drones;
            DeployedId = deployedId ?? string.Empty;
            Parade = parade;
        }

        public string PlayerId { get; }
        public int Vehicles { get; }
        public int Patrols { get; }
        public bool AirDefense { get; }
        public bool Drones { get; }
        public string DeployedId { get; }
        public bool Parade { get; }
        public bool Deployed => DeployedId.Length > 0;

        public static ArmyLook From(GameState state, ArmyProps props)
        {
            var techs = state.ResearchedTechIds;
            return new ArmyLook(
                state.CountryId,
                ArmyDisplayRules.Vehicles(state.Army, props.ArmyPerVehicle, props.Vehicles),
                ArmyDisplayRules.Patrols(state.Army, props.PatrolArmy),
                techs.Contains(props.AirDefenseTechId),
                techs.Contains(props.DronesTechId),
                state.DeployedCountryId,
                ArmyDisplayRules.ParadeShown(state.LastParadeMonth, state.Month));
        }

        public bool Equals(ArmyLook other) =>
            PlayerId == other.PlayerId && Vehicles == other.Vehicles && Patrols == other.Patrols && AirDefense == other.AirDefense
            && Drones == other.Drones && DeployedId == other.DeployedId && Parade == other.Parade;

        public override bool Equals(object obj) => obj is ArmyLook other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(PlayerId, Vehicles, Patrols, AirDefense, Drones, DeployedId, Parade);
    }
}
