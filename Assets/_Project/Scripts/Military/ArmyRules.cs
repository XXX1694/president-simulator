using System;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Military
{
    public sealed class ArmyRules
    {
        public const float MaxStat = 100f;
        private const float Percent = 0.01f;

        private readonly BalanceConfig _config;

        public ArmyRules(BalanceConfig config)
        {
            _config = config;
        }

        public double Cost(GameState state, ArmyOrder order) => order switch
        {
            ArmyOrder.Drills => state.Gdp * _config.DrillsCostShare,
            ArmyOrder.Rearm => state.Gdp * _config.RearmCostShare,
            ArmyOrder.Parade => state.Gdp * _config.ParadeCostShare,
            _ => 0d
        };

        public double Refund(GameState state) => state.Gdp * _config.DownsizeRefundShare;

        public double DeployCost(GameState state) => state.Gdp * _config.DeployCostShare;

        public float ArmyChange(ArmyOrder order) => order switch
        {
            ArmyOrder.Drills => _config.DrillsArmyGain,
            ArmyOrder.Rearm => _config.RearmArmyGain,
            ArmyOrder.Downsize => -_config.DownsizeArmyLoss,
            _ => 0f
        };

        public float ReadinessChange(ArmyOrder order) => order switch
        {
            ArmyOrder.Drills => _config.DrillsReadinessGain,
            ArmyOrder.Parade => -_config.ParadeReadinessLoss,
            _ => 0f
        };

        public float ApprovalChange(ArmyOrder order) => order switch
        {
            ArmyOrder.Parade => _config.ParadeApprovalGain,
            ArmyOrder.Downsize => -_config.DownsizeApprovalLoss,
            _ => 0f
        };

        public int RearmMonthsLeft(GameState state) => MonthsLeft(state, state.LastRearmMonth, _config.RearmCooldownMonths);

        public int ParadeMonthsLeft(GameState state) => MonthsLeft(state, state.LastParadeMonth, _config.ParadeCooldownMonths);

        public bool OrderedThisMonth(GameState state) => state.LastArmyOrderMonth == state.Month;

        public bool CanOrder(GameState state, ArmyOrder order)
        {
            if (state.IsOver || OrderedThisMonth(state))
                return false;

            return order switch
            {
                ArmyOrder.Drills => (state.Army < MaxStat || state.Readiness < MaxStat) && CanPay(state, order),
                ArmyOrder.Rearm => state.Army < MaxStat && CanPay(state, order) && RearmMonthsLeft(state) == 0,
                ArmyOrder.Parade => state.Army >= _config.ParadeMinArmy && CanPay(state, order) && ParadeMonthsLeft(state) == 0,
                ArmyOrder.Downsize => state.Army >= _config.DownsizeArmyLoss && state.Approval - _config.DownsizeApprovalLoss >= _config.OustedApproval,
                _ => false
            };
        }

        public bool TryOrder(GameState state, ArmyOrder order)
        {
            if (!CanOrder(state, order))
                return false;

            state.Treasury -= Cost(state, order);
            state.Army = Mathf.Clamp(state.Army + ArmyChange(order), 0f, MaxStat);
            state.Readiness = Mathf.Clamp(state.Readiness + ReadinessChange(order), 0f, MaxStat);
            state.Approval = Mathf.Clamp(state.Approval + ApprovalChange(order), 0f, MaxStat);
            if (order == ArmyOrder.Rearm)
                state.LastRearmMonth = state.Month;
            if (order == ArmyOrder.Parade)
                state.LastParadeMonth = state.Month;
            if (order == ArmyOrder.Downsize)
                state.Treasury += Refund(state);

            state.LastArmyOrderMonth = state.Month;
            JournalRules.Add(state, JournalKind.Army, JournalTexts.Army(order));
            return true;
        }

        public float ReadinessFactor(float readiness)
        {
            return 1f + _config.ReadinessSwing * (readiness - _config.BaseReadiness) * Percent;
        }

        public float CrisisStrength(GameState state, string countryId, float counterIntel)
        {
            return state.Army * ReadinessFactor(state.Readiness) + DeploymentBonus(state, countryId) + counterIntel;
        }

        public float DeploymentBonus(GameState state, string countryId)
        {
            return IsDeployedAt(state, countryId) ? _config.DeployCrisisBonus : 0f;
        }

        public static bool IsDeployedAt(GameState state, string countryId)
        {
            return state.IsDeployed && !string.IsNullOrEmpty(countryId) && state.DeployedCountryId == countryId;
        }

        public bool MovedThisMonth(GameState state) => state.LastDeployMonth == state.Month;

        public bool CanDeploy(GameState state, string countryId)
        {
            if (state.IsOver || MovedThisMonth(state) || IsDeployedAt(state, countryId))
                return false;

            var relation = DiplomacyRules.Find(state, countryId);
            return relation != null && !relation.HasSecurity && state.Treasury >= DeployCost(state);
        }

        public bool TryDeploy(GameState state, string countryId, string countryName)
        {
            if (!CanDeploy(state, countryId))
                return false;

            state.Treasury -= DeployCost(state);
            state.DeployedCountryId = countryId;
            state.LastDeployMonth = state.Month;
            JournalRules.Add(state, JournalKind.Army, JournalTexts.Deploy(countryName));
            return true;
        }

        public bool CanRecall(GameState state) => !state.IsOver && state.IsDeployed && !MovedThisMonth(state);

        public bool TryRecall(GameState state)
        {
            if (!CanRecall(state))
                return false;

            state.DeployedCountryId = string.Empty;
            state.LastDeployMonth = state.Month;
            JournalRules.Add(state, JournalKind.Army, JournalTexts.Recall);
            return true;
        }

        public float NextReadiness(GameState state)
        {
            var next = state.Readiness + (_config.BaseReadiness - state.Readiness) * _config.ReadinessInertia;
            return Mathf.Clamp(next, 0f, MaxStat);
        }

        public void Advance(GameState state)
        {
            state.Readiness = NextReadiness(state);
            if (!state.IsDeployed)
                return;

            var relation = DiplomacyRules.Find(state, state.DeployedCountryId);
            if (relation == null || relation.HasSecurity)
            {
                state.DeployedCountryId = string.Empty;
                return;
            }

            DiplomacyRules.ChangeRelation(relation, -_config.DeployRelationLoss);
        }

        public static float HostileDemand(GameState state, BalanceConfig config)
        {
            var demand = config.HostileSecurityDemand * DiplomacyRules.HostileCount(state);
            var deployed = state.IsDeployed ? DiplomacyRules.Find(state, state.DeployedCountryId) : null;
            if (deployed != null && deployed.Value < 0)
                demand -= config.HostileSecurityDemand * config.DeployedHostileDemandShare;
            return demand;
        }

        private bool CanPay(GameState state, ArmyOrder order) => state.Treasury >= Cost(state, order);

        private static int MonthsLeft(GameState state, int lastMonth, int cooldown)
        {
            if (lastMonth == GameState.Never)
                return 0;

            return Math.Max(0, lastMonth + cooldown - state.Month);
        }
    }
}
