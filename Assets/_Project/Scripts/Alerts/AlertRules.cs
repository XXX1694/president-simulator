using System;
using System.Collections.Generic;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;

namespace PresidentSimulator.Alerts
{
    public static class AlertRules
    {
        public static List<Alert> Evaluate(GameState state, BalanceConfig config, IReadOnlyList<TechDefinition> techs, PromiseDefinition promise, Func<string, string> countryName)
        {
            var alerts = new List<Alert>();
            if (state.IsOver)
                return alerts;

            var monthsLeft = Math.Max(0, config.TermLengthMonths - state.Month);
            var electionNear = monthsLeft <= config.AlertMonthsLeft;

            if (state.Approval < config.OustedApproval + config.AlertApprovalMargin)
                alerts.Add(new Alert(AlertSeverity.Danger, "Рейтинг близок к отставке"));
            if (state.Treasury < 0d)
                alerts.Add(new Alert(AlertSeverity.Warning, "Казна в минусе"));
            if (electionNear && state.Approval < config.ReelectionApproval)
                alerts.Add(new Alert(AlertSeverity.Warning, $"Рейтинг ниже проходного, до выборов {monthsLeft} мес."));
            foreach (var relation in state.Relations)
            {
                if (relation.Value <= config.AlertHostileRelation)
                    alerts.Add(new Alert(AlertSeverity.Warning, $"{countryName(relation.CountryId)}: отношения {relation.Value}"));
            }

            if (electionNear && promise != null && !IsOnTrack(state, promise, config))
                alerts.Add(new Alert(AlertSeverity.Warning, "Обещание под угрозой"));
            if (IsResearchIdle(state, techs))
                alerts.Add(new Alert(AlertSeverity.Info, "Наука простаивает"));

            return alerts;
        }

        public static bool TryWorst(IReadOnlyList<Alert> alerts, out AlertSeverity worst)
        {
            worst = AlertSeverity.Info;
            foreach (var alert in alerts)
            {
                if (alert.Severity > worst)
                    worst = alert.Severity;
            }

            return alerts.Count > 0;
        }

        public static bool IsOnTrack(GameState state, PromiseDefinition promise, BalanceConfig config)
        {
            var elapsed = Math.Min(1f, (float)state.Month / config.TermLengthMonths);
            return PromiseRules.IsKept(state, promise) || PromiseRules.Progress(state, promise) >= elapsed;
        }

        private static bool IsResearchIdle(GameState state, IReadOnlyList<TechDefinition> techs)
        {
            if (techs == null || TechRules.Find(techs, state.ActiveTechId) != null)
                return false;

            foreach (var tech in techs)
            {
                if (tech != null && TechRules.IsAvailable(state, tech))
                    return true;
            }

            return false;
        }
    }
}
