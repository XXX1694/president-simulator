using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PresidentSimulator.Economy;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using PresidentSimulator.Technology;

namespace PresidentSimulator.Alerts
{
    public static class AlertRules
    {
        private const float Percent = 100f;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public static List<Alert> Evaluate(GameState state, BalanceConfig config, IReadOnlyList<TechDefinition> techs, PromiseDefinition promise, Func<string, string> countryName, IReadOnlyList<SocialGroupDefinition> groups = null, float? electionForecast = null)
        {
            var alerts = new List<Alert>();
            if (state.IsOver)
                return alerts;

            var monthsLeft = Math.Max(0, config.TermLengthMonths - state.Month);
            var electionNear = monthsLeft <= config.AlertMonthsLeft;

            if (state.Approval < config.OustedApproval + config.AlertApprovalMargin)
                alerts.Add(new Alert(AlertSeverity.Danger, "Рейтинг близок к отставке", AlertKind.Resignation));
            if (state.DebtRatio > 0d)
                alerts.Add(DebtAlert(state, config));
            if (electionNear && (electionForecast ?? ElectionRules.Score(state, config)) < config.ReelectionApproval)
                alerts.Add(new Alert(AlertSeverity.Warning, $"Рейтинг ниже проходного, до выборов {monthsLeft} мес.", AlertKind.Election));
            foreach (var relation in state.Relations)
            {
                if (relation.Value <= config.AlertHostileRelation)
                    alerts.Add(new Alert(AlertSeverity.Warning, $"{countryName(relation.CountryId)}: отношения {relation.Value}", AlertKind.Relation, relation.CountryId));
            }

            if (electionNear && promise != null && !IsOnTrack(state, promise, config))
                alerts.Add(new Alert(AlertSeverity.Warning, "Обещание под угрозой", AlertKind.Promise));
            AddEconomy(alerts, state, config);
            AddMarket(alerts, state, config);
            AddSociety(alerts, state, config, groups);
            if (IsResearchIdle(state, techs))
                alerts.Add(new Alert(AlertSeverity.Info, "Наука простаивает", AlertKind.Research));

            return alerts.OrderByDescending(alert => alert.Severity).ToList();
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

        private static void AddEconomy(List<Alert> alerts, GameState state, BalanceConfig config)
        {
            if (state.Inflation > config.HighInflation)
                alerts.Add(new Alert(AlertSeverity.Danger, $"Инфляция {Rate(state.Inflation)}%: выше {Share(config.HighInflation)}% тормозит рост", AlertKind.Inflation));
            else if (state.Inflation > config.ToleratedInflation)
                alerts.Add(new Alert(AlertSeverity.Warning, $"Инфляция {Rate(state.Inflation)}%", AlertKind.Inflation));
            if (state.Unemployment > config.ToleratedUnemployment)
                alerts.Add(new Alert(AlertSeverity.Warning, $"Безработица {Rate(state.Unemployment)}%", AlertKind.Unemployment));
        }

        private static Alert DebtAlert(GameState state, BalanceConfig config)
        {
            var debt = Share((float)state.DebtRatio);
            if (state.DebtRatio > IndicatorRules.DangerousDebt(config))
                return new Alert(AlertSeverity.Danger, $"Долг {debt}% ВВП: банкротство при {Share(config.BankruptcyDebtRatio)}%", AlertKind.Debt);

            return state.DebtRatio > config.ToleratedDebt
                ? new Alert(AlertSeverity.Warning, $"Долг {debt}% ВВП отнимает рейтинг", AlertKind.Debt)
                : new Alert(AlertSeverity.Info, $"Долг {debt}% ВВП, терпимо до {Share(config.ToleratedDebt)}%", AlertKind.Debt);
        }

        private static void AddMarket(List<Alert> alerts, GameState state, BalanceConfig config)
        {
            var phase = MarketRules.Phase(state, config);
            if (phase == MarketPhase.Slump)
                alerts.Add(new Alert(AlertSeverity.Info, "Спад на рынке: дефицит даёт больше роста", AlertKind.Market, nameof(MarketPhase.Slump)));
            else if (phase == MarketPhase.Boom)
                alerts.Add(new Alert(AlertSeverity.Info, "Подъём на рынке: дефицит разгоняет цены", AlertKind.Market, nameof(MarketPhase.Boom)));
        }

        private static void AddSociety(List<Alert> alerts, GameState state, BalanceConfig config, IReadOnlyList<SocialGroupDefinition> groups)
        {
            if (groups == null)
                return;

            foreach (var group in groups)
            {
                if (group != null && SocietyRules.Find(state, group.Id) != null && SocietyRules.Mood(state, group, config) == GroupMood.Discontent)
                    alerts.Add(new Alert(AlertSeverity.Warning, $"{group.Title}: недовольство", AlertKind.Group, group.Id));
            }
        }

        private static string Rate(float fraction) => (fraction * Percent).ToString("0.0", Culture);

        private static string Share(float fraction) => (fraction * Percent).ToString("0.#", Culture);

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
