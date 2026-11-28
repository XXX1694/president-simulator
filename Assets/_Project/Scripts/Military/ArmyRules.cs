using System;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Military
{
    public sealed class ArmyRules
    {
        private const float MaxStat = 100f;

        private readonly BalanceConfig _config;

        public ArmyRules(BalanceConfig config)
        {
            _config = config;
        }

        public double Cost(GameState state, ArmyOrder order) => order switch
        {
            ArmyOrder.Drills => state.Gdp * _config.DrillsCostShare,
            ArmyOrder.Rearm => state.Gdp * _config.RearmCostShare,
            _ => 0d
        };

        public double Refund(GameState state) => state.Gdp * _config.DownsizeRefundShare;

        public float ArmyChange(ArmyOrder order) => order switch
        {
            ArmyOrder.Drills => _config.DrillsArmyGain,
            ArmyOrder.Rearm => _config.RearmArmyGain,
            ArmyOrder.Downsize => -_config.DownsizeArmyLoss,
            _ => 0f
        };

        public int RearmMonthsLeft(GameState state)
        {
            if (state.LastRearmMonth == GameState.Never)
                return 0;

            return Math.Max(0, state.LastRearmMonth + _config.RearmCooldownMonths - state.Month);
        }

        public bool OrderedThisMonth(GameState state) => state.LastArmyOrderMonth == state.Month;

        public bool CanOrder(GameState state, ArmyOrder order)
        {
            if (state.IsOver || OrderedThisMonth(state))
                return false;

            return order switch
            {
                ArmyOrder.Drills => state.Army < MaxStat && state.Treasury >= Cost(state, order),
                ArmyOrder.Rearm => state.Army < MaxStat && state.Treasury >= Cost(state, order) && RearmMonthsLeft(state) == 0,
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
            if (order == ArmyOrder.Rearm)
                state.LastRearmMonth = state.Month;
            if (order == ArmyOrder.Downsize)
            {
                state.Treasury += Refund(state);
                state.Approval = Mathf.Clamp(state.Approval - _config.DownsizeApprovalLoss, 0f, MaxStat);
            }

            state.LastArmyOrderMonth = state.Month;
            JournalRules.Add(state, JournalKind.Army, JournalTexts.Army(order));
            return true;
        }
    }
}
