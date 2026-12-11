using System.Collections.Generic;
using System.Linq;

namespace PresidentSimulator.Controls
{
    public static class ControlCatalog
    {
        private const string IdPrefix = "a1000001-0000-4000-8000-0000000000";
        private const string Keyboard = "<Keyboard>/";

        public static IReadOnlyList<ControlBinding> All { get; } = new[]
        {
            Fixed(ControlAction.Menu, InputActionNames.Menu, "01", "escape", ControlScope.Always),
            Fixed(ControlAction.Confirm, InputActionNames.Confirm, "04", "enter", ControlScope.Always),
            Fixed(ControlAction.Confirm, InputActionNames.Confirm, "05", "numpadEnter", ControlScope.Always),
            Key(ControlAction.EndTurn, InputActionNames.EndTurn, "03", "space"),
            Key(ControlAction.PanUp, InputActionNames.Pan, "11", "w"),
            Key(ControlAction.PanDown, InputActionNames.Pan, "12", "s"),
            Key(ControlAction.PanLeft, InputActionNames.Pan, "13", "a"),
            Key(ControlAction.PanRight, InputActionNames.Pan, "14", "d"),
            Fixed(ControlAction.PanUp, InputActionNames.Pan, "21", "upArrow", ControlScope.Map),
            Fixed(ControlAction.PanDown, InputActionNames.Pan, "22", "downArrow", ControlScope.Map),
            Fixed(ControlAction.PanLeft, InputActionNames.Pan, "23", "leftArrow", ControlScope.Map),
            Fixed(ControlAction.PanRight, InputActionNames.Pan, "24", "rightArrow", ControlScope.Map),
            Key(ControlAction.ZoomIn, InputActionNames.Zoom, "38", "e"),
            Key(ControlAction.ZoomOut, InputActionNames.Zoom, "37", "q"),
            Fixed(ControlAction.ZoomOut, InputActionNames.Zoom, "31", "minus", ControlScope.Map),
            Fixed(ControlAction.ZoomIn, InputActionNames.Zoom, "32", "equals", ControlScope.Map),
            Fixed(ControlAction.ZoomOut, InputActionNames.Zoom, "34", "numpadMinus", ControlScope.Map),
            Fixed(ControlAction.ZoomIn, InputActionNames.Zoom, "35", "numpadPlus", ControlScope.Map),
            Key(ControlAction.Home, InputActionNames.Home, "41", "f"),
            Fixed(ControlAction.Home, InputActionNames.Home, "42", "home", ControlScope.Map),
            Key(ControlAction.Policy, InputActionNames.Policy, "51", "digit1"),
            Key(ControlAction.Diplomacy, InputActionNames.Diplomacy, "52", "digit2"),
            Key(ControlAction.Science, InputActionNames.Science, "53", "digit3"),
            Key(ControlAction.Economy, InputActionNames.Economy, "54", "digit4"),
            Key(ControlAction.Army, InputActionNames.Army, "55", "digit5"),
            Key(ControlAction.Laws, InputActionNames.Laws, "56", "digit6"),
            Key(ControlAction.Intel, InputActionNames.Intel, "57", "digit7"),
            Key(ControlAction.Journal, InputActionNames.Journal, "60", "j"),
            Key(ControlAction.Alerts, InputActionNames.Alerts, "61", "n"),
            Key(ControlAction.History, InputActionNames.History, "40", "h"),
            Key(ControlAction.LayerRelations, InputActionNames.LayerRelations, "62", "r"),
            Key(ControlAction.LayerLabels, InputActionNames.LayerLabels, "63", "l"),
            Key(ControlAction.LayerCapitals, InputActionNames.LayerCapitals, "64", "c"),
            Key(ControlAction.Choice1, InputActionNames.Choice1, "71", "digit1", ControlScope.Choice),
            Key(ControlAction.Choice2, InputActionNames.Choice2, "72", "digit2", ControlScope.Choice),
            Key(ControlAction.Choice3, InputActionNames.Choice3, "73", "digit3", ControlScope.Choice),
            Key(ControlAction.Choice4, InputActionNames.Choice4, "74", "digit4", ControlScope.Choice),
            Fixed(ControlAction.Choice1, InputActionNames.Choice1, "75", "numpad1", ControlScope.Choice),
            Fixed(ControlAction.Choice2, InputActionNames.Choice2, "76", "numpad2", ControlScope.Choice),
            Fixed(ControlAction.Choice3, InputActionNames.Choice3, "77", "numpad3", ControlScope.Choice),
            Fixed(ControlAction.Choice4, InputActionNames.Choice4, "78", "numpad4", ControlScope.Choice)
        };

        public static IReadOnlyList<ControlAction> Rebindable { get; } = All.Where(binding => binding.Rebindable).Select(binding => binding.Action).ToArray();

        public static ControlBinding Primary(ControlAction action)
        {
            return All.FirstOrDefault(binding => binding.Action == action && binding.Rebindable) ?? All.FirstOrDefault(binding => binding.Action == action);
        }

        public static int ChoiceIndex(ControlAction action) => action >= ControlAction.Choice1 && action <= ControlAction.Choice4 ? action - ControlAction.Choice1 : -1;

        public static string Title(ControlAction action) => action switch
        {
            ControlAction.Menu => "Меню и назад",
            ControlAction.Confirm => "Основная кнопка",
            ControlAction.EndTurn => "Следующий месяц",
            ControlAction.PanUp => "Глобус вверх",
            ControlAction.PanDown => "Глобус вниз",
            ControlAction.PanLeft => "Глобус влево",
            ControlAction.PanRight => "Глобус вправо",
            ControlAction.ZoomIn => "Приблизить",
            ControlAction.ZoomOut => "Отдалить",
            ControlAction.Home => "К своей стране",
            ControlAction.Policy => "Политика",
            ControlAction.Diplomacy => "Дипломатия",
            ControlAction.Science => "Наука",
            ControlAction.Economy => "Экономика",
            ControlAction.Army => "Армия",
            ControlAction.Laws => "Законы",
            ControlAction.Intel => "Разведка",
            ControlAction.Journal => "Журнал",
            ControlAction.Alerts => "Оповещения",
            ControlAction.History => "История",
            ControlAction.LayerRelations => "Цвета отношений",
            ControlAction.LayerLabels => "Подписи",
            ControlAction.LayerCapitals => "Столицы",
            ControlAction.Choice1 => "Вариант 1",
            ControlAction.Choice2 => "Вариант 2",
            ControlAction.Choice3 => "Вариант 3",
            ControlAction.Choice4 => "Вариант 4",
            _ => action.ToString()
        };

        private static ControlBinding Key(ControlAction action, string actionName, string id, string key, ControlScope scope = ControlScope.Map)
        {
            return new ControlBinding(action, actionName, IdPrefix + id, Keyboard + key, scope, true);
        }

        private static ControlBinding Fixed(ControlAction action, string actionName, string id, string key, ControlScope scope)
        {
            return new ControlBinding(action, actionName, IdPrefix + id, Keyboard + key, scope, false);
        }
    }
}
