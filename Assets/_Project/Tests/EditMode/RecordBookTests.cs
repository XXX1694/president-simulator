using NUnit.Framework;
using PresidentSimulator.Records;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Tests
{
    public sealed class RecordBookTests
    {
        [Test]
        public void Register_Defeat_IsIgnored()
        {
            var book = new RecordBook();

            Assert.That(book.Register(new GameState { CountryId = "KAZ", Outcome = GameOutcome.LostElection, ElectionResult = 49f }), Is.False);
            Assert.That(book.Entries, Is.Empty);
        }

        [Test]
        public void Register_BetterWin_UpdatesBest()
        {
            var book = new RecordBook();
            book.Register(new GameState { CountryId = "KAZ", Outcome = GameOutcome.Reelected, ElectionResult = 55f });

            var improved = book.Register(new GameState { CountryId = "KAZ", Outcome = GameOutcome.Reelected, ElectionResult = 61f });

            Assert.That(improved, Is.True);
            Assert.That(book.Find("KAZ", Difficulty.Normal).BestApproval, Is.EqualTo(61f));
            Assert.That(book.Find("KAZ", Difficulty.Normal).Wins, Is.EqualTo(2));
        }

        [Test]
        public void Register_KeepsDifficultiesApart()
        {
            var book = new RecordBook();
            book.Register(new GameState { CountryId = "KAZ", Outcome = GameOutcome.Reelected, ElectionResult = 55f, Difficulty = Difficulty.Hard });

            Assert.That(book.Find("KAZ", Difficulty.Normal), Is.Null);
        }
    }
}
