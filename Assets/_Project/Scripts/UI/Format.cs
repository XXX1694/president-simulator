using System.Globalization;

namespace PresidentSimulator.UI
{
    public static class Format
    {
        private const double BillionsPerTrillion = 1000d;
        private const float Percent = 100f;
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        public static string Money(double billions)
        {
            var sign = billions < 0d ? "-" : string.Empty;
            return sign + Magnitude(System.Math.Abs(billions));
        }

        public static string SignedMoney(double billions)
        {
            var sign = billions < 0d ? "-" : "+";
            return sign + Magnitude(System.Math.Abs(billions));
        }

        public static string Percentage(float fraction) => (fraction * Percent).ToString("0", Culture) + "%";

        public static string SignedPercentage(float fraction)
        {
            var value = fraction * Percent;
            return (value >= 0f ? "+" : string.Empty) + value.ToString("0.0", Culture) + "%";
        }

        public static string Points(float value) => value.ToString("0", Culture);

        public static string SignedPoints(float value) => (value >= 0f ? "+" : string.Empty) + value.ToString("0.0", Culture);

        public static string Millions(float value) => value.ToString("0.#", Culture) + "M";

        private static string Magnitude(double billions)
        {
            return billions >= BillionsPerTrillion
                ? "$" + (billions / BillionsPerTrillion).ToString("0.00", Culture) + "T"
                : "$" + billions.ToString("0.0", Culture) + "B";
        }
    }
}
