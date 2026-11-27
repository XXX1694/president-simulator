using System;
using UnityEngine;

namespace PresidentSimulator.Records
{
    public static class RecordStore
    {
        private const string PrefsKey = "president-simulator.records.v1";

        public static RecordBook Load()
        {
            var json = PlayerPrefs.GetString(PrefsKey, string.Empty);
            if (string.IsNullOrEmpty(json))
                return new RecordBook();

            try
            {
                return JsonUtility.FromJson<RecordBook>(json) ?? new RecordBook();
            }
            catch (ArgumentException)
            {
                return new RecordBook();
            }
        }

        public static void Save(RecordBook book)
        {
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(book));
            PlayerPrefs.Save();
        }
    }
}
