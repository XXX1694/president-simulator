using System.IO;
using NUnit.Framework;
using PresidentSimulator.Journal;
using PresidentSimulator.Save;
using PresidentSimulator.Simulation;
using UnityEngine;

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
        public void SaveThenLoad_RestoresSectionState()
        {
            var state = new GameState
            {
                CountryId = "KAZ",
                Month = 9,
                LastLawMonth = 6,
                LastArmyOrderMonth = 8,
                LastRearmMonth = 4,
                LoanDue = 14.56d,
                LoanDueMonth = 15,
                LastIntelMonth = 9,
                CrisisArmyBonus = 10f,
                CrisisBonusUntilMonth = 13,
                ForecastEventId = "Drought",
                ForecastEventMonth = 10
            };
            state.EnactedLawIds.Add("TaxBreaks");
            JournalRules.Add(state, JournalKind.Law, "Закон");
            JournalRules.Add(state, JournalKind.Army, "Армия");

            _saves.Save(state);
            Assert.That(_saves.TryLoad(out var restored), Is.True);

            Assert.That(restored.EnactedLawIds, Is.EquivalentTo(new[] { "TaxBreaks" }));
            Assert.That(restored.LastLawMonth, Is.EqualTo(6));
            Assert.That(restored.LastArmyOrderMonth, Is.EqualTo(8));
            Assert.That(restored.LastRearmMonth, Is.EqualTo(4));
            Assert.That(restored.LoanDue, Is.EqualTo(14.56d));
            Assert.That(restored.LoanDueMonth, Is.EqualTo(15));
            Assert.That(restored.HasLoan, Is.True);
            Assert.That(restored.LastIntelMonth, Is.EqualTo(9));
            Assert.That(restored.CrisisArmyBonus, Is.EqualTo(10f));
            Assert.That(restored.CrisisBonusUntilMonth, Is.EqualTo(13));
            Assert.That(restored.ForecastEventId, Is.EqualTo("Drought"));
            Assert.That(restored.ForecastEventMonth, Is.EqualTo(10));
            Assert.That(restored.Journal.Count, Is.EqualTo(2));
            Assert.That(restored.Journal[0].Text, Is.EqualTo("Армия"));
            Assert.That(restored.Journal[0].Kind, Is.EqualTo(JournalKind.Army));
            Assert.That(restored.Journal[0].Month, Is.EqualTo(9));
        }

        [Test]
        public void NewState_HasNoSectionActivity()
        {
            var state = new GameState();

            Assert.That(state.HasLoan, Is.False);
            Assert.That(state.LastLawMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.LastArmyOrderMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.LastIntelMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.Journal, Is.Empty);
        }

        [Test]
        public void TryLoad_CorruptFile_ReturnsFalse()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, "campaign.json"), "{ not json");

            Assert.That(_saves.TryLoad(out _), Is.False);
        }

        [Test]
        public void HasFile_WithoutFiles_IsFalse()
        {
            Assert.That(_saves.HasFile, Is.False);
        }

        [Test]
        public void HasFile_NewerVersionSave_IsTrue_ButCannotBeContinued()
        {
            var file = new SaveFile { Version = SaveSystem.CurrentVersion + 1, State = new GameState { CountryId = "KAZ", Month = 5 } };
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, "campaign.json"), JsonUtility.ToJson(file));

            Assert.That(_saves.HasSave, Is.False);
            Assert.That(_saves.HasFile, Is.True);
        }

        [Test]
        public void Save_OverNewerVersionFile_KeepsItUnderSeparateName()
        {
            WriteNewerVersionFile("campaign.json");

            _saves.Save(new GameState { CountryId = "UZB", Month = 1 });

            var keptPath = Path.Combine(_directory, NewerVersionFileName());
            Assert.That(File.Exists(keptPath), Is.True);
            Assert.That(JsonUtility.FromJson<SaveFile>(File.ReadAllText(keptPath)).State.CountryId, Is.EqualTo("KAZ"));
            Assert.That(_saves.TryLoad(out var state), Is.True);
            Assert.That(state.CountryId, Is.EqualTo("UZB"));
        }

        [Test]
        public void Save_OverNewerVersionFileAndBackup_KeepsBoth()
        {
            WriteNewerVersionFile("campaign.json");
            WriteNewerVersionFile("campaign.json.bak");

            _saves.Save(new GameState { CountryId = "UZB" });

            Assert.That(File.Exists(Path.Combine(_directory, NewerVersionFileName())), Is.True);
            Assert.That(File.Exists(Path.Combine(_directory, NewerVersionCopyName())), Is.True);
        }

        [Test]
        public void HasNewerVersionFile_DetectsNewerSave_AndClearsAfterSave()
        {
            WriteNewerVersionFile("campaign.json");
            Assert.That(_saves.HasNewerVersionFile, Is.True);

            _saves.Save(new GameState { CountryId = "UZB" });

            Assert.That(_saves.HasNewerVersionFile, Is.False);
        }

        [Test]
        public void HasNewerVersionFile_CurrentSave_IsFalse()
        {
            _saves.Save(new GameState { CountryId = "KAZ" });

            Assert.That(_saves.HasNewerVersionFile, Is.False);
        }

        [Test]
        public void Delete_KeepsNewerVersionFileSetAside()
        {
            WriteNewerVersionFile("campaign.json");
            _saves.Save(new GameState { CountryId = "UZB" });

            _saves.Delete();

            Assert.That(File.Exists(Path.Combine(_directory, NewerVersionFileName())), Is.True);
            Assert.That(_saves.HasFile, Is.False);
        }

        [Test]
        public void HasFile_OnlyBackupLeft_IsTrue()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, "campaign.json.bak"), "{ not json");

            Assert.That(_saves.HasFile, Is.True);
        }

        [Test]
        public void HasFile_AfterDelete_IsFalse()
        {
            _saves.Save(new GameState { CountryId = "KAZ" });
            _saves.Save(new GameState { CountryId = "KAZ", Month = 2 });

            _saves.Delete();

            Assert.That(_saves.HasFile, Is.False);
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

        private void WriteNewerVersionFile(string name)
        {
            var file = new SaveFile { Version = SaveSystem.CurrentVersion + 1, State = new GameState { CountryId = "KAZ", Month = 5 } };
            Directory.CreateDirectory(_directory);
            File.WriteAllText(Path.Combine(_directory, name), JsonUtility.ToJson(file));
        }

        private static string NewerVersionFileName() => $"campaign.v{SaveSystem.CurrentVersion + 1}.json";

        private static string NewerVersionCopyName() => $"campaign.v{SaveSystem.CurrentVersion + 1}-2.json";
    }
}
