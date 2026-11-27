using NUnit.Framework;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Tests
{
    public sealed class SeasonRulesTests
    {
        [TestCase(0, Season.Winter)]
        [TestCase(1, Season.Winter)]
        [TestCase(2, Season.Spring)]
        [TestCase(4, Season.Spring)]
        [TestCase(5, Season.Summer)]
        [TestCase(8, Season.Autumn)]
        [TestCase(10, Season.Autumn)]
        [TestCase(11, Season.Winter)]
        [TestCase(14, Season.Spring)]
        public void Of_MapsMonthToSeason(int month, Season expected)
        {
            Assert.That(SeasonRules.Of(month), Is.EqualTo(expected));
        }

        [Test]
        public void YearProgress_FillsByDecember()
        {
            Assert.That(SeasonRules.YearProgress(0), Is.EqualTo(1f / 12f).Within(0.0001f));
            Assert.That(SeasonRules.YearProgress(11), Is.EqualTo(1f).Within(0.0001f));
            Assert.That(SeasonRules.YearProgress(12), Is.EqualTo(1f / 12f).Within(0.0001f));
        }
    }
}
