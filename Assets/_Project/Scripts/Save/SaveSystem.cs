using System;
using System.Globalization;
using System.IO;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Save
{
    public sealed class SaveSystem
    {
        public const int CurrentVersion = 10;
        private const string FileName = "campaign.json";
        private const string TempSuffix = ".tmp";
        private const string BackupSuffix = ".bak";

        private readonly string _path;

        public SaveSystem(string directory)
        {
            _path = Path.Combine(directory, FileName);
        }

        private enum Probe
        {
            Missing,
            Damaged,
            Unsupported,
            Ready
        }

        public static SaveSystem CreateDefault() => new(Application.persistentDataPath);

        public bool HasSave => TryLoad(out _);

        public bool HasFile => File.Exists(_path) || File.Exists(BackupPath);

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

        public bool TryLoad(out GameState state)
        {
            state = null;
            var probe = TryRead(_path, out var file);
            if (probe == Probe.Unsupported)
                return false;

            if (probe != Probe.Ready)
            {
                if (TryRead(BackupPath, out file) != Probe.Ready)
                    return false;

                RestoreFromBackup();
            }

            if (file.State.IsOver || string.IsNullOrEmpty(file.State.CountryId))
                return false;

            state = file.State;
            return true;
        }

        public void Finish(GameState finished)
        {
            Save(finished);
            Delete();
        }

        public void Delete()
        {
            DeleteFile(TempPath);
            if (DeleteFile(BackupPath))
                DeleteFile(_path);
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

        private void RestoreFromBackup()
        {
            try
            {
                File.Copy(BackupPath, _path, true);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save file could not be restored: {exception.Message}");
            }
        }

        private static Probe TryRead(string path, out SaveFile file)
        {
            file = null;
            if (!File.Exists(path))
                return Probe.Missing;

            var read = Read(path);
            if (read?.State == null)
                return Probe.Damaged;
            if (!SaveMigrator.TryUpgrade(read, CurrentVersion))
                return Probe.Unsupported;

            file = read;
            return Probe.Ready;
        }

        private static bool DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
                return true;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Save file could not be deleted: {exception.Message}");
                return false;
            }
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
