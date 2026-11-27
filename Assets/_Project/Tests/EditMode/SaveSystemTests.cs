using System.IO;
using NUnit.Framework;
using PresidentSimulator.Save;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Tests
{
    public sealed class SaveSystemTests
    {
        private string _directory;
        private SaveSystem _saves;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "president-simulator-tests", Path.GetRandomFileName());
            _saves = new SaveSystem(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [Test]
        public void TryLoad_WithoutFile_ReturnsFalse()
        {
            Assert.That(_saves.TryLoad(out _), Is.False);
            Assert.That(_saves.HasSave, Is.False);
        }

        [Test]
        public void SaveThenLoad_RestoresState()
        {
            var state = new GameState
            {
                CountryId = "KAZ",
                Seed = 7,
                Month = 13,
                Gdp = 275.5d,
                Treasury = -4.25d,
                Approval = 61.5f,
                Army = 44f,
                Policy = new Policy { TaxRate = 0.22f, SpendingRate = 0.25f, DefenseWeight = 0.4f }
            };

            _saves.Save(state);
            var loaded = _saves.TryLoad(out var restored);

            Assert.That(loaded, Is.True);
            Assert.That(restored.Month, Is.EqualTo(13));
            Assert.That(restored.Gdp, Is.EqualTo(275.5d));
            Assert.That(restored.Treasury, Is.EqualTo(-4.25d));
            Assert.That(restored.Approval, Is.EqualTo(61.5f));
            Assert.That(restored.Policy.TaxRate, Is.EqualTo(0.22f));
            Assert.That(restored.Policy.DefenseWeight, Is.EqualTo(0.4f));
        }

        [Test]
        public void TryLoad_CorruptFile_ReturnsFalse()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, "campaign.json"), "{ not json");

            Assert.That(_saves.TryLoad(out _), Is.False);
        }

        [Test]
        public void TryLoad_FinishedGame_ReturnsFalse()
        {
            _saves.Save(new GameState { CountryId = "KAZ", Outcome = GameOutcome.Reelected });

            Assert.That(_saves.TryLoad(out _), Is.False);
        }

        [Test]
        public void Delete_RemovesSave()
        {
            _saves.Save(new GameState { CountryId = "KAZ" });

            _saves.Delete();

            Assert.That(_saves.HasSave, Is.False);
        }
    }
}
