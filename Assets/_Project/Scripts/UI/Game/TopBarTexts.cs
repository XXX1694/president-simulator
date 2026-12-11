using System.Globalization;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class TopBarTexts
    {
        private const float Percent = 100f;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public static string Treasury(GameState state, BalanceConfig config)
        {
            var debt = state.DebtRatio > 0d ? $"Долг {Share((float)state.DebtRatio)}% ВВП. " : string.Empty;
            var loan = state.HasLoan ? "Невозвращённый заём входит в долг. " : string.Empty;
            return $"{debt}{loan}Долг выше {Share(config.ToleratedDebt)}% ВВП отнимает рейтинг, выше {Share(config.BankruptcyDebtRatio)}% — банкротство.";
        }

        public static string Gdp() => "От него зависят налоговые сборы.";

        public static string Growth() => "Прирост ВВП в пересчёте на год.";

        public static string Inflation(BalanceConfig config)
        {
            return $"Выше {Share(config.ToleratedInflation)}% отнимает рейтинг, выше {Share(config.HighInflation)}% тормозит рост. Её разгоняют дефицит и заём.";
        }

        public static string Unemployment(BalanceConfig config)
        {
            return $"Выше {Share(config.ToleratedUnemployment)}% отнимает рейтинг. Её снижают рост экономики и умеренные налоги.";
        }

        public static string Approval(BalanceConfig config)
        {
            return $"Ниже {Share(config.OustedApproval / Percent)}% — отставка, на выборах нужно {Share(config.ReelectionApproval / Percent)}%.";
        }

        public static string Army(float secureLevel, int hostileNeighbours, BalanceConfig config)
        {
            var level = secureLevel.ToString("0", Culture);
            var reason = hostileNeighbours > 0 ? $", каждый враждебный сосед поднимает порог на {config.HostileSecurityDemand.ToString("0", Culture)}" : string.Empty;
            return $"Ниже {level} отнимает рейтинг{reason}. Её усиливают расходы на оборону.";
        }

        public static string Since(string change) => $"С прошлого хода: {change}";

        private static string Share(float fraction) => (fraction * Percent).ToString("0.#", Culture);
    }
}
