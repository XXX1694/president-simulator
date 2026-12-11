using System.Collections.Generic;

namespace PresidentSimulator.Controls
{
    public static class KeyNames
    {
        private const string DigitPrefix = "digit";
        private const string NumpadPrefix = "numpad";
        private const string NumpadLabel = "Num ";

        private static readonly Dictionary<string, string> Names = new()
        {
            ["space"] = "Пробел",
            ["enter"] = "Enter",
            ["numpadenter"] = "Num Enter",
            ["escape"] = "Esc",
            ["tab"] = "Tab",
            ["backspace"] = "Backspace",
            ["home"] = "Home",
            ["end"] = "End",
            ["pageup"] = "PgUp",
            ["pagedown"] = "PgDn",
            ["insert"] = "Ins",
            ["delete"] = "Del",
            ["uparrow"] = "Вверх",
            ["downarrow"] = "Вниз",
            ["leftarrow"] = "Влево",
            ["rightarrow"] = "Вправо",
            ["minus"] = "-",
            ["equals"] = "=",
            ["numpadplus"] = "Num +",
            ["numpadminus"] = "Num -",
            ["numpadmultiply"] = "Num *",
            ["numpaddivide"] = "Num /",
            ["numpadperiod"] = "Num .",
            ["backquote"] = "`",
            ["leftbracket"] = "[",
            ["rightbracket"] = "]",
            ["semicolon"] = ";",
            ["quote"] = "'",
            ["comma"] = ",",
            ["period"] = ".",
            ["slash"] = "/",
            ["backslash"] = "\\",
            ["leftshift"] = "Shift",
            ["rightshift"] = "Shift",
            ["leftctrl"] = "Ctrl",
            ["rightctrl"] = "Ctrl",
            ["leftalt"] = "Alt",
            ["rightalt"] = "Alt",
            ["leftmeta"] = "Cmd",
            ["rightmeta"] = "Cmd",
            ["capslock"] = "Caps Lock"
        };

        public static string Display(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;

            var key = path.Substring(path.LastIndexOf('/') + 1);
            if (key.Length == 0)
                return string.Empty;

            var lower = key.ToLowerInvariant();
            if (Names.TryGetValue(lower, out var name))
                return name;
            if (lower.StartsWith(DigitPrefix))
                return key.Substring(DigitPrefix.Length);
            if (lower.StartsWith(NumpadPrefix))
                return NumpadLabel + key.Substring(NumpadPrefix.Length);
            if (key.Length == 1)
                return key.ToUpperInvariant();

            return char.ToUpperInvariant(key[0]) + key.Substring(1);
        }
    }
}
