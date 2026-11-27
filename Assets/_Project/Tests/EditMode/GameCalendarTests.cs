using NUnit.Framework;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Tests
{
    public sealed class GameCalendarTests
    {
        [TestCase(0, "January 2027")]
        [TestCase(11, "December 2027")]
        [TestCase(13, "February 2028")]
        [TestCase(47, "December 2030")]
        public void Format_ReturnsMonthAndYear(int month, string expected)
        {
            Assert.That(GameCalendar.Format(2027, month), Is.EqualTo(expected));
        }
    }
}
