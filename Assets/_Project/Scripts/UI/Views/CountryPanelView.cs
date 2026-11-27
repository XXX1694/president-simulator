using System;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class CountryPanelView
    {
        private const string OpenClassName = "country-panel--open";
        private const string PlayerClassName = "country-panel--player";
        private const string HostileClassName = "relation__fill--hostile";
        private const float RelationRange = 200f;
        private const float RelationOffset = 100f;
        private const float Percent = 100f;

        private readonly VisualElement _root;
        private readonly VisualElement _swatch;
        private readonly Label _name;
        private readonly Label _initial;
        private readonly Label _leader;
        private readonly Label _leaderTitle;
        private readonly Label _capital;
        private readonly Label _population;
        private readonly Label _character;
        private readonly Label _focus;
        private readonly Label _relationValue;
        private readonly VisualElement _relationFill;

        public CountryPanelView(VisualElement root)
        {
            _root = root;
            _swatch = root.Q<VisualElement>("country-swatch");
            _name = root.Q<Label>("country-panel-name");
            _initial = root.Q<Label>("leader-initial");
            _leader = root.Q<Label>("country-leader");
            _leaderTitle = root.Q<Label>("country-leader-title");
            _capital = root.Q<Label>("country-capital");
            _population = root.Q<Label>("country-population");
            _character = root.Q<Label>("country-character");
            _focus = root.Q<Label>("country-focus");
            _relationValue = root.Q<Label>("relation-value");
            _relationFill = root.Q<VisualElement>("relation-fill");

            var close = root.Q<Button>("country-close");
            close.focusable = false;
            close.clicked += () => CloseRequested?.Invoke();
        }

        public event Action CloseRequested;

        public bool IsOpen => _root.ClassListContains(OpenClassName);

        public void Show(CountryDefinition country, bool isPlayer)
        {
            _swatch.style.backgroundColor = country.MapColor;
            _name.text = country.DisplayName;
            _leader.text = isPlayer ? "You" : country.LeaderName;
            _initial.text = string.IsNullOrEmpty(country.LeaderName) ? string.Empty : country.LeaderName.Substring(0, 1);
            _leaderTitle.text = country.LeaderTitle;
            _capital.text = country.Capital;
            _population.text = Format.Millions(country.PopulationMillions);
            _character.text = country.Character;
            _focus.text = country.Focus;

            var relation = country.InitialRelation;
            _relationValue.text = (relation > 0 ? "+" : string.Empty) + relation;
            _relationFill.style.width = Length.Percent(Percent * (relation + RelationOffset) / RelationRange);
            _relationFill.EnableInClassList(HostileClassName, relation < 0);

            _root.EnableInClassList(PlayerClassName, isPlayer);
            _root.AddToClassList(OpenClassName);
        }

        public void Hide() => _root.RemoveFromClassList(OpenClassName);
    }
}
