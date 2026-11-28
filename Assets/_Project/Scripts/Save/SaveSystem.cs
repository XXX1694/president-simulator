using System;
using System.Globalization;
using System.IO;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Save
{
    public sealed class SaveSystem
    {
        public const int CurrentVersion = 8;
        private const string FileName = "campaign.json";
        private const string TempSuffix = ".tmp";
        private const string BackupSuffix = ".bak";

        private readonly string _path;

        public SaveSystem(string directory)
        {
            _path = Path.Combine(directory, FileName);
        }

        public static SaveSystem CreateDefault() => new(Application.persistentDataPath);

        public bool HasSave => TryLoad(out _);

        private string TempPath => _path + TempSuffix;
        private string BackupPath => _path + BackupSuffix;

        public bool Save(GameState state)
        {
            var file = new SaveFile
            {
                Version = CurrentVersion,
                SavedAtUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                State = state
            };

            try
            {
                Write(JsonUtility.ToJson(file));
                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save file could not be written: {exception.Message}");
                return false;
            }
        }

        private void Write(string json)
        {
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(TempPath, json);
            if (File.Exists(_path))
                File.Replace(TempPath, _path, BackupPath);
            else
                File.Move(TempPath, _path);
        }

        public bool TryLoad(out GameState state)
        {
            state = null;
            var file = ReadUpgraded(_path) ?? ReadUpgraded(BackupPath);
            if (file == null || file.State.IsOver || string.IsNullOrEmpty(file.State.CountryId))
                return false;

            state = file.State;
            return true;
        }

        public void Delete()
        {
            DeleteFile(_path);
            DeleteFile(BackupPath);
            DeleteFile(TempPath);
        }

        private static SaveFile ReadUpgraded(string path)
        {
            if (!File.Exists(path))
                return null;

            var file = Read(path);
            return SaveMigrator.TryUpgrade(file, CurrentVersion) ? file : null;
        }

        private static void DeleteFile(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }

        private static SaveFile Read(string path)
        {
            try
            {
                return JsonUtility.FromJson<SaveFile>(File.ReadAllText(path));
            }
            catch (Exception exception) when (exception is IOException or ArgumentException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save file could not be read: {exception.Message}");
                return null;
            }
        }
    }
}
