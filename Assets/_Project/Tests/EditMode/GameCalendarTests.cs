using NUnit.Framework;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Tests
{
    public sealed class GameCalendarTests
    {
        [TestCase(0, "Январь 2027")]
        [TestCase(11, "Декабрь 2027")]
        [TestCase(13, "Февраль 2028")]
        [TestCase(47, "Декабрь 2030")]
        public void Format_ReturnsMonthAndYear(int month, string expected)
        {
            Assert.That(GameCalendar.Format(2027, month), Is.EqualTo(expected));
        }
    }
}
