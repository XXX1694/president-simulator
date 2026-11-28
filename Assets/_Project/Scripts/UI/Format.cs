using System.Globalization;

namespace PresidentSimulator.UI
{
    public static class Format
    {
        private const double BillionsPerTrillion = 1000d;
        private const float Percent = 100f;
        private const double SmallAmount = 10d;
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public static string Money(double billions)
        {
            var sign = billions < 0d ? "−" : string.Empty;
            return sign + Magnitude(System.Math.Abs(billions));
        }

        public static string SignedMoney(double billions)
        {
            var sign = billions < 0d ? "−" : "+";
            return sign + Magnitude(System.Math.Abs(billions));
        }

        public static string SignedAmount(double billions) => (billions < 0d ? "−" : "+") + System.Math.Abs(billions).ToString("0.00", Culture);

        public static string SignedShare(float fraction) => (fraction >= 0f ? "+" : "−") + System.Math.Abs(fraction * Percent).ToString("0.0", Culture) + " п. п.";

        public static string Plural(int count, string one, string few, string many)
        {
            var tens = count % 100;
            var units = count % 10;
            if (tens is >= 11 and <= 14)
                return many;
            return units == 1 ? one : units is >= 2 and <= 4 ? few : many;
        }

        public static string Amount(double billions) => System.Math.Abs(billions).ToString("0.00", Culture);

        public static string Magnitude(float value) => System.Math.Abs(value).ToString("0.0", Culture);

        public static string Percentage(float fraction) => (fraction * Percent).ToString("0", Culture) + "%";

        public static string SignedPercentage(float fraction)
        {
            var value = fraction * Percent;
            return (value >= 0f ? "+" : "−") + System.Math.Abs(value).ToString("0.0", Culture) + "%";
        }

        public static string Rate(float fraction) => (fraction * Percent).ToString("0.0", Culture) + "%";

        public static string Points(float value) => value.ToString("0", Culture);

        public static string SignedPoints(float value) => (value >= 0f ? "+" : "−") + System.Math.Abs(value).ToString("0.0", Culture);

        public static string SignedInt(int value) => (value >= 0 ? "+" : "−") + System.Math.Abs(value).ToString(Culture);

        public static string SignedCompact(float value) => (value >= 0f ? "+" : "−") + System.Math.Abs(value).ToString("0.#", Culture);

        public static string Decimal(float value) => value.ToString("0.#", Culture);

        public static string Millions(float value) => value.ToString("0.#", Culture) + " млн";

        private static string Magnitude(double billions)
        {
            return billions >= BillionsPerTrillion
                ? "$" + (billions / BillionsPerTrillion).ToString("0.00", Culture) + " трлн"
                : "$" + billions.ToString(billions < SmallAmount ? "0.00" : "0.0", Culture) + " млрд";
        }
    }
}
