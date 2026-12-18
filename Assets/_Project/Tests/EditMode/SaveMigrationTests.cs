using System.IO;
using NUnit.Framework;
using PresidentSimulator.Economy;
using PresidentSimulator.Save;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class SaveMigrationTests
    {
        private const string FileName = "campaign.json";
        private const string Core = "\"<CountryId>k__BackingField\":\"KAZ\",\"<Month>k__BackingField\":5,\"<Gdp>k__BackingField\":260.0,\"<Treasury>k__BackingField\":12.5,\"<Approval>k__BackingField\":51.0,\"<Army>k__BackingField\":40.0,\"<Policy>k__BackingField\":{\"<TaxRate>k__BackingField\":0.25,\"<SpendingRate>k__BackingField\":0.2}";
        private const string Sections = ",\"<LastLawMonth>k__BackingField\":3,\"<LastArmyOrderMonth>k__BackingField\":-1,\"<LastRearmMonth>k__BackingField\":-1,\"<LoanDue>k__BackingField\":14.5,\"<LoanDueMonth>k__BackingField\":9,\"<LastIntelMonth>k__BackingField\":-1,\"<CrisisBonusUntilMonth>k__BackingField\":-1,\"<ForecastEventMonth>k__BackingField\":-1,\"<EnactedLawIds>k__BackingField\":[\"TaxBreaks\"]";

        private string _directory;
        private SaveSystem _saves;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "president-simulator-tests", Path.GetRandomFileName());
            Directory.CreateDirectory(_directory);
            _saves = new SaveSystem(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, true);
        }

        [Test]
        public void VersionSeven_Loads_AndKeepsItsData()
        {
            Write(Legacy(7, Core + Sections));

            Assert.That(_saves.TryLoad(out var state), Is.True);
            Assert.That(state.Month, Is.EqualTo(5));
            Assert.That(state.Policy.TaxRate, Is.EqualTo(0.25f));
            Assert.That(state.LastLawMonth, Is.EqualTo(3));
            Assert.That(state.HasLoan, Is.True);
            Assert.That(state.LoanDue, Is.EqualTo(14.5d));
            Assert.That(state.EnactedLawIds, Is.EquivalentTo(new[] { "TaxBreaks" }));
        }

        [Test]
        public void VersionSeven_GetsEmptySociety_ThenPreparedValues()
        {
            Write(Legacy(7, Core + Sections));
            var config = ScriptableObject.CreateInstance<BalanceConfig>();
            var group = TestGroups.Create("Workers", 1f);

            Assert.That(_saves.TryLoad(out var state), Is.True);
            Assert.That(state.Groups, Is.Empty);
            Assert.That(state.History, Is.Empty);
            NewGameFactory.Prepare(state, null, config, new[] { group });

            Assert.That(state.Inflation, Is.EqualTo(config.BaseInflation));
            Assert.That(state.Unemployment, Is.EqualTo(config.NaturalUnemployment));
            Assert.That(SocietyRules.Find(state, "Workers"), Is.Not.Null);
            Object.DestroyImmediate(config);
            Object.DestroyImmediate(group);
        }

        [Test]
        public void VersionSix_Loads_WithNoSectionActivity()
        {
            Write(Legacy(6, Core));

            Assert.That(_saves.TryLoad(out var state), Is.True);
            Assert.That(state.LastLawMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.LastArmyOrderMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.LastRearmMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.LastIntelMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.HasLoan, Is.False);
            Assert.That(state.ForecastEventMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.Journal, Is.Empty);
            Assert.That(state.EnactedLawIds, Is.Empty);
            Assert.That(state.Relations, Is.Not.Null);
        }

        [Test]
        public void VersionEight_Loads_WithEmptyEventSchedule()
        {
            Write(Legacy(8, Core + Sections + ",\"<Inflation>k__BackingField\":0.07,\"<Unemployment>k__BackingField\":0.05"));

            Assert.That(_saves.TryLoad(out var state), Is.True);
            Assert.That(state.Inflation, Is.EqualTo(0.07f));
            Assert.That(state.Scheduled, Is.Empty);
            Assert.That(state.EventLog, Is.Empty);
            Assert.That(state.MarketIndex, Is.EqualTo(0f));
        }

        [Test]
        public void OlderHistory_GetsTheCurrentBudgetAndTax_SoNothingJumpsOnLoad()
        {
            const string history = ",\"<History>k__BackingField\":[{\"<Month>k__BackingField\":3,\"<Approval>k__BackingField\":50.0},{\"<Month>k__BackingField\":4,\"<Approval>k__BackingField\":51.0}]";
            Write(Legacy(9, Core + Sections + history));

            Assert.That(_saves.TryLoad(out var state), Is.True);

            var gap = MacroRules.BudgetGap(state, 0f);
            Assert.That(gap, Is.Not.EqualTo(0f));
            Assert.That(state.History, Has.Count.EqualTo(2));
            Assert.That(state.History[0].BudgetGap, Is.EqualTo(gap));
            Assert.That(state.History[1].TaxRate, Is.EqualTo(state.Policy.TaxRate));

            var config = ScriptableObject.CreateInstance<BalanceConfig>();
            Assert.That(MacroRules.UsualGap(state, config, gap), Is.EqualTo(gap).Within(1e-6f));
            Assert.That(MacroRules.HabitualTax(state, config), Is.EqualTo(state.Policy.TaxRate).Within(1e-6f));
            Object.DestroyImmediate(config);
        }

        [Test]
        public void VersionTen_GetsBaseReadiness_AndTroopsInBarracks()
        {
            const string readiness = ",\"<Readiness>k__BackingField\":0.0,\"<LastDeployMonth>k__BackingField\":0,\"<LastParadeMonth>k__BackingField\":0";
            Write(Legacy(10, Core + Sections + readiness));

            Assert.That(_saves.TryLoad(out var state), Is.True);

            Assert.That(state.Readiness, Is.EqualTo(50f));
            Assert.That(state.IsDeployed, Is.False);
            Assert.That(state.LastDeployMonth, Is.EqualTo(GameState.Never));
            Assert.That(state.LastParadeMonth, Is.EqualTo(GameState.Never));
        }

        [Test]
        public void CurrentVersionHistory_WithoutTaxRate_GetsTheCurrentTax()
        {
            const string history = ",\"<History>k__BackingField\":[{\"<Month>k__BackingField\":3,\"<Approval>k__BackingField\":50.0,\"<TaxRate>k__BackingField\":0.3},{\"<Month>k__BackingField\":4,\"<Approval>k__BackingField\":51.0}]";
            Write(Legacy(SaveSystem.CurrentVersion, Core + Sections + history));

            Assert.That(_saves.TryLoad(out var state), Is.True);

            Assert.That(state.History[0].TaxRate, Is.EqualTo(0.3f).Within(1e-6f));
            Assert.That(state.History[1].TaxRate, Is.EqualTo(state.Policy.TaxRate));
        }

        [Test]
        public void OlderSave_HasNoMonthChange_SoTheTopBarShowsNoDeltas()
        {
            Write(Legacy(9, Core + Sections));

            Assert.That(_saves.TryLoad(out var state), Is.True);

            Assert.That(state.BeforeTurn, Is.Not.Null);
            Assert.That(MonthChange.TryRead(state, out _), Is.False);
        }

        [Test]
        public void SnapshotThatWasNeverWritten_IsNotTakenForAFirstTurn()
        {
            var state = new GameState { Month = 0, Treasury = 30d, Gdp = 260d, BeforeTurn = new IndicatorSnapshot { Month = 0 } };

            Assert.That(MonthChange.TryRead(state, out _), Is.False);
        }

        [Test]
        public void SaveThenLoad_KeepsTheValuesBeforeTheTurn()
        {
            Write(Legacy(9, Core + Sections));
            Assert.That(_saves.TryLoad(out var state), Is.True);
            state.BeforeTurn = new IndicatorSnapshot { Month = state.Month, Treasury = state.Treasury + 1.5d, Approval = state.Approval - 0.5f, Army = state.Army - 1f };

            Assert.That(_saves.Save(state), Is.True);
            Assert.That(_saves.TryLoad(out var restored), Is.True);

            Assert.That(MonthChange.TryRead(restored, out var change), Is.True);
            Assert.That(change.Treasury, Is.EqualTo(-1.5d).Within(1e-9d));
            Assert.That(change.Approval, Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(change.Army, Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void VersionFive_IsRejected()
        {
            Write(Legacy(5, Core));

            Assert.That(_saves.TryLoad(out _), Is.False);
        }

        [Test]
        public void NewerVersion_IsRejected()
        {
            Write(Legacy(SaveSystem.CurrentVersion + 1, Core + Sections));

            Assert.That(_saves.TryLoad(out _), Is.False);
        }

        [Test]
        public void LoadedLegacySave_IsWrittenInCurrentVersion()
        {
            Write(Legacy(7, Core + Sections));
            Assert.That(_saves.TryLoad(out var state), Is.True);

            _saves.Save(state);

            StringAssert.Contains("\"<Version>k__BackingField\":" + SaveSystem.CurrentVersion, File.ReadAllText(MainPath));
        }

        [Test]
        public void SecondSave_KeepsPreviousAsBackup()
        {
            _saves.Save(new GameState { CountryId = "KAZ", Month = 1 });
            _saves.Save(new GameState { CountryId = "KAZ", Month = 2 });

            Assert.That(File.Exists(MainPath + ".bak"), Is.True);
            Assert.That(File.Exists(MainPath + ".tmp"), Is.False);
        }

        [Test]
        public void CorruptSave_FallsBackToBackup()
        {
            _saves.Save(new GameState { CountryId = "KAZ", Month = 1 });
            _saves.Save(new GameState { CountryId = "KAZ", Month = 2 });
            File.WriteAllText(MainPath, "{ broken");

            Assert.That(_saves.TryLoad(out var state), Is.True);
            Assert.That(state.Month, Is.EqualTo(1));
            Assert.That(File.ReadAllText(MainPath), Is.EqualTo(File.ReadAllText(MainPath + ".bak")));
        }

        [Test]
        public void NewerSave_IsNotReplacedByOlderBackup()
        {
            _saves.Save(new GameState { CountryId = "KAZ", Month = 1 });
            _saves.Save(new GameState { CountryId = "KAZ", Month = 2 });
            var newer = Legacy(SaveSystem.CurrentVersion + 1, Core + Sections);
            Write(newer);

            Assert.That(_saves.TryLoad(out _), Is.False);
            Assert.That(File.ReadAllText(MainPath), Is.EqualTo(newer));
        }

        [Test]
        public void Save_ToUnwritablePlace_ReportsFailure()
        {
            var blocker = Path.Combine(_directory, "blocker");
            File.WriteAllText(blocker, "x");
            var blocked = new SaveSystem(Path.Combine(blocker, "inside"));

            Assert.That(blocked.Save(new GameState { CountryId = "KAZ" }), Is.False);
        }

        [Test]
        public void FinishedGame_DoesNotComeBackFromBackup()
        {
            _saves.Save(new GameState { CountryId = "KAZ", Month = 47 });
            _saves.Save(new GameState { CountryId = "KAZ", Month = 48, Outcome = GameOutcome.Reelected });

            Assert.That(_saves.TryLoad(out _), Is.False);
        }

        [Test]
        public void Finish_LeavesNothingToContinue()
        {
            _saves.Save(new GameState { CountryId = "KAZ", Month = 46 });
            _saves.Save(new GameState { CountryId = "KAZ", Month = 47 });

            _saves.Finish(new GameState { CountryId = "KAZ", Month = 48, Outcome = GameOutcome.Reelected });

            Assert.That(_saves.HasSave, Is.False);
            Assert.That(Directory.GetFiles(_directory), Is.Empty);
        }

        [Test]
        public void Delete_RemovesBackupToo()
        {
            _saves.Save(new GameState { CountryId = "KAZ", Month = 1 });
            _saves.Save(new GameState { CountryId = "KAZ", Month = 2 });

            _saves.Delete();

            Assert.That(_saves.HasSave, Is.False);
            Assert.That(File.Exists(MainPath + ".bak"), Is.False);
        }

        [Test]
        public void SaveThenLoad_RestoresSociety()
        {
            var state = new GameState { CountryId = "KAZ", Month = 4, Inflation = 0.081f, Unemployment = 0.055f };
            state.Groups.Add(new GroupState { GroupId = "Business", Offset = -12.5f, Mood = GroupMood.Discontent });
            state.History.Add(new MonthRecord { Month = 4, Approval = 44f, Inflation = 0.081f });

            _saves.Save(state);
            Assert.That(_saves.TryLoad(out var restored), Is.True);

            Assert.That(restored.Inflation, Is.EqualTo(0.081f));
            Assert.That(restored.Unemployment, Is.EqualTo(0.055f));
            Assert.That(restored.Groups[0].GroupId, Is.EqualTo("Business"));
            Assert.That(restored.Groups[0].Offset, Is.EqualTo(-12.5f));
            Assert.That(restored.Groups[0].Mood, Is.EqualTo(GroupMood.Discontent));
            Assert.That(restored.History[0].Approval, Is.EqualTo(44f));
        }

        private string MainPath => Path.Combine(_directory, FileName);

        private void Write(string json) => File.WriteAllText(MainPath, json);

        private static string Legacy(int version, string state)
        {
            return "{\"<Version>k__BackingField\":" + version + ",\"<SavedAtUtc>k__BackingField\":\"2026-11-27T00:00:00Z\",\"<State>k__BackingField\":{" + state + "}}";
        }
    }
}
