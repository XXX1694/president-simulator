using System;
using System.Globalization;
using System.IO;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Save
{
    public sealed class SaveSystem
    {
        public const int CurrentVersion = 2;
        private const string FileName = "campaign.json";
        private const string TempSuffix = ".tmp";

        private readonly string _path;

        public SaveSystem(string directory)
        {
            _path = Path.Combine(directory, FileName);
        }

        public static SaveSystem CreateDefault() => new(Application.persistentDataPath);

        public bool HasSave => TryLoad(out _);

        public void Save(GameState state)
        {
            var file = new SaveFile
            {
                Version = CurrentVersion,
                SavedAtUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                State = state
            };

            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var tempPath = _path + TempSuffix;
            File.WriteAllText(tempPath, JsonUtility.ToJson(file));
            File.Copy(tempPath, _path, true);
            File.Delete(tempPath);
        }

        public bool TryLoad(out GameState state)
        {
            state = null;
            if (!File.Exists(_path))
                return false;

            var file = Read();
            if (file is not { Version: CurrentVersion, State: not null })
                return false;
            if (file.State.IsOver || string.IsNullOrEmpty(file.State.CountryId))
                return false;

            state = file.State;
            return true;
        }

        public void Delete()
        {
            if (File.Exists(_path))
                File.Delete(_path);
        }

        private SaveFile Read()
        {
            try
            {
                return JsonUtility.FromJson<SaveFile>(File.ReadAllText(_path));
            }
            catch (Exception exception) when (exception is IOException or ArgumentException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save file could not be read: {exception.Message}");
                return null;
            }
        }
    }
}
