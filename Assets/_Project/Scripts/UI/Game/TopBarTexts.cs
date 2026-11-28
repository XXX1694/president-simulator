using System.Globalization;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class TopBarTexts
    {
        private const float Percent = 100f;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public static string Treasury(BalanceConfig config)
        {
            return $"Долг до {Share(config.ToleratedDebt)}% ВВП рейтингу не вредит, выше отнимает его, выше {Share(config.BankruptcyDebtRatio)}% — банкротство.";
        }

        public static string Gdp() => "Размер экономики. От него зависят налоговые сборы.";

        public static string Growth() => "Прирост ВВП в пересчёте на год. Нажмите, чтобы увидеть, из чего он складывается.";

        public static string Inflation(BalanceConfig config)
        {
            return $"Рост цен за год. До {Share(config.ToleratedInflation)}% терпимо, выше отнимает рейтинг, выше {Share(config.HighInflation)}% тормозит рост. Её разгоняют дефицит и заём.";
        }

        public static string Unemployment(BalanceConfig config)
        {
            return $"Доля людей без работы. До {Share(config.ToleratedUnemployment)}% терпимо, выше отнимает рейтинг. Её снижают рост экономики и умеренные налоги.";
        }

        public static string Approval(BalanceConfig config)
        {
            return $"Ниже {Share(config.OustedApproval / Percent)}% — отставка, на выборах нужно {Share(config.ReelectionApproval / Percent)}%. Нажмите, чтобы увидеть, из чего он складывается.";
        }

        public static string Army(float secureLevel, int hostileNeighbours, BalanceConfig config)
        {
            var level = secureLevel.ToString("0", Culture);
            var reason = hostileNeighbours > 0 ? $" Каждый враждебный сосед поднимает порог на {config.HostileSecurityDemand.ToString("0", Culture)}." : string.Empty;
            return $"Боеспособность от 0 до 100. Ниже {level} отнимает рейтинг.{reason} Растёт от расходов на оборону.";
        }

        public static string Since(string change) => $"С прошлого хода: {change}";

        private static string Share(float fraction) => (fraction * Percent).ToString("0.#", Culture);
    }
}
