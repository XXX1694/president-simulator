using System.Collections;
using System.IO;
using NUnit.Framework;
using PresidentSimulator.Core;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PresidentSimulator.Tests
{
    public sealed class FullTermPlayTests
    {
        private const string CountryId = "KAZ";
        private const string SaveFileName = "campaign.json";
        private const string RecordsKey = "president-simulator.records.v1";
        private const int MaxFrames = 30000;
        private static readonly string[] SaveSuffixes = { string.Empty, ".bak", ".tmp" };

        private string _stash;
        private string _records;
        private bool _hadRecords;

        [SetUp]
        public void StashPlayerData()
        {
            _stash = Path.Combine(Path.GetTempPath(), "president-simulator-playmode", Path.GetRandomFileName());
            Directory.CreateDirectory(_stash);
            foreach (var suffix in SaveSuffixes)
            {
                if (File.Exists(SavePath(suffix)))
                    File.Move(SavePath(suffix), StashPath(suffix));
            }

            _hadRecords = PlayerPrefs.HasKey(RecordsKey);
            _records = PlayerPrefs.GetString(RecordsKey, string.Empty);
        }

        [TearDown]
        public void RestorePlayerData()
        {
            foreach (var suffix in SaveSuffixes)
            {
                if (File.Exists(SavePath(suffix)))
                    File.Delete(SavePath(suffix));
                if (File.Exists(StashPath(suffix)))
                    File.Move(StashPath(suffix), SavePath(suffix));
            }

            if (_hadRecords)
                PlayerPrefs.SetString(RecordsKey, _records);
            else
                PlayerPrefs.DeleteKey(RecordsKey);
            PlayerPrefs.Save();
            Directory.Delete(_stash, true);
        }

        [UnityTest]
        public IEnumerator NewTerm_PlaysToTheEnd_WithoutErrors()
        {
            GameSession.LaunchMode = LaunchMode.NewGame;
            GameSession.CountryId = CountryId;
            GameSession.Difficulty = Difficulty.Normal;
            yield return SceneManager.LoadSceneAsync(SceneNames.Game);
            yield return null;

            var controller = Object.FindAnyObjectByType<GameController>();
            var events = Object.FindAnyObjectByType<EventPopup>(FindObjectsInactive.Include);
            var promises = Object.FindAnyObjectByType<PromisePopup>(FindObjectsInactive.Include);
            var summary = Object.FindAnyObjectByType<MonthSummaryWindow>(FindObjectsInactive.Include);
            Assert.That(controller, Is.Not.Null);
            Assert.That(controller.State, Is.Not.Null);
            Assert.That(controller.State.CountryId, Is.EqualTo(CountryId));

            for (var frame = 0; frame < MaxFrames && !controller.State.IsOver; frame++)
            {
                Step(controller, events, promises, summary);
                yield return null;
            }

            Assert.That(controller.State.IsOver, Is.True);
            Assert.That(controller.State.Outcome, Is.Not.EqualTo(GameOutcome.InProgress));
        }

        private static void Step(GameController controller, EventPopup events, PromisePopup promises, MonthSummaryWindow summary)
        {
            if (events.IsOpen)
                events.Press(0);
            else if (promises.IsOpen)
                promises.Press(0);
            else if (summary.IsOpen)
                summary.Dismiss();
            else if (!controller.IsModalOpen)
                controller.EndMonth();
        }

        private static string SavePath(string suffix) => Path.Combine(Application.persistentDataPath, SaveFileName + suffix);

        private string StashPath(string suffix) => Path.Combine(_stash, SaveFileName + suffix);
    }
}
