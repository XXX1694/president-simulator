using System;
using System.Globalization;
using PresidentSimulator.Reports;

namespace PresidentSimulator.UI
{
    public static class HistoryTexts
    {
        public const string Empty = "Данные появятся после первого хода";
        public const string Election = "Выборы";

        private const float Percent = 100f;
        private const float BillionsPerTrillion = 1000f;
        private const string Minus = "−";
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public static string Title(HistoryMetric metric) => metric switch
        {
            HistoryMetric.Approval => "Рейтинг",
            HistoryMetric.Inflation => "Инфляция",
            HistoryMetric.Unemployment => "Безработица",
            HistoryMetric.Treasury => "Казна",
            HistoryMetric.Growth => "Рост ВВП",
            _ => string.Empty
        };

        public static string Value(HistoryMetric metric, float value) => metric switch
        {
            HistoryMetric.Treasury => Format.Money(value),
            HistoryMetric.Growth => Format.SignedPercentage(value / Percent),
            _ => Format.Rate(value / Percent)
        };

        public static string Axis(HistoryMetric metric, float value)
        {
            var sign = value < 0f ? Minus : string.Empty;
            var size = Math.Abs(value);
            if (metric != HistoryMetric.Treasury)
                return sign + Number(size) + "%";

            return size >= BillionsPerTrillion
                ? sign + "$" + Number(size / BillionsPerTrillion) + " трлн"
                : sign + "$" + Number(size) + " млрд";
        }

        public static string Threshold(HistoryThresholdKind kind, string value) => Label(kind) + " " + value;

        public static string Point(string date, string value) => date + ": " + value;

        public static string Range(string low, string high) => $"за срок от {low} до {high}";

        private static string Label(HistoryThresholdKind kind) => kind switch
        {
            HistoryThresholdKind.Reelection => "Проходной балл",
            HistoryThresholdKind.Ousted => "Отставка",
            HistoryThresholdKind.ToleratedInflation => "Терпимо",
            HistoryThresholdKind.HighInflation => "Тормозит рост",
            HistoryThresholdKind.ToleratedUnemployment => "Терпимо",
            _ => string.Empty
        };

        private static string Number(float value) => value.ToString("0.##", Culture);
    }
}
