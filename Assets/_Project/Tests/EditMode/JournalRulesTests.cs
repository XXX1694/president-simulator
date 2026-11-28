using NUnit.Framework;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Tests
{
    public sealed class JournalRulesTests
    {
        [Test]
        public void Add_PutsNewestFirstWithMonthAndKind()
        {
            var state = new GameState { Month = 3 };
            JournalRules.Add(state, JournalKind.Law, "first");
            state.Month = 4;

            JournalRules.Add(state, JournalKind.Army, "second");

            Assert.That(state.Journal[0].Text, Is.EqualTo("second"));
            Assert.That(state.Journal[0].Month, Is.EqualTo(4));
            Assert.That(state.Journal[0].Kind, Is.EqualTo(JournalKind.Army));
            Assert.That(state.Journal[1].Text, Is.EqualTo("first"));
        }

        [Test]
        public void Add_KeepsOnlyTheCap()
        {
            var state = new GameState();

            for (var i = 0; i < JournalRules.MaxEntries + 15; i++)
                JournalRules.Add(state, JournalKind.Event, i.ToString());

            Assert.That(state.Journal.Count, Is.EqualTo(JournalRules.MaxEntries));
            Assert.That(state.Journal[0].Text, Is.EqualTo((JournalRules.MaxEntries + 14).ToString()));
        }

        [Test]
        public void Latest_ReturnsAtMostRequested()
        {
            var state = new GameState();
            for (var i = 0; i < 4; i++)
                JournalRules.Add(state, JournalKind.Event, i.ToString());

            Assert.That(JournalRules.Latest(state, 3).Count, Is.EqualTo(3));
            Assert.That(JournalRules.Latest(state, 10).Count, Is.EqualTo(4));
            Assert.That(JournalRules.Latest(state, 3)[0].Text, Is.EqualTo("3"));
        }
    }
}
