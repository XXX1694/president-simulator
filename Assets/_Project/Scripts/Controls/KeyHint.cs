namespace PresidentSimulator.Controls
{
    public static class KeyHint
    {
        private const string Style = "  <size=70%><alpha=#99>";

        public static string Compose(string title, string key) => string.IsNullOrEmpty(key) ? title : title + Style + key;
    }
}
