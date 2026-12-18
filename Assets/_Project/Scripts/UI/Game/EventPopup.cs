using System;
using System.Collections.Generic;
using PresidentSimulator.Controls;
using PresidentSimulator.Events;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class EventPopup : MonoBehaviour
    {
        [SerializeField] private ModalWindow _window;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Image _art;
        [SerializeField] private Button[] _choices = Array.Empty<Button>();
        [SerializeField] private TMP_Text[] _labels = Array.Empty<TMP_Text>();

        private EventDefinition _current;

        public event Action<EventChoice> Chosen;

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            for (var i = 0; i < _choices.Length; i++)
            {
                var index = i;
                _choices[i].onClick.AddListener(() => Choose(index));
            }
        }

        public void Show(EventDefinition definition, GameState state, BalanceConfig config, Func<string, string> countryName, Func<string, string> groupName)
        {
            _current = definition;
            _title.text = definition.Title;
            _text.text = definition.Text;
            _art.sprite = definition.Art;
            _art.transform.parent.gameObject.SetActive(definition.Art != null);
            for (var i = 0; i < _choices.Length; i++)
            {
                var available = i < definition.Choices.Count;
                _choices[i].gameObject.SetActive(available);
                if (available)
                    _labels[i].text = Describe(definition.Choices[i], ChoiceKey(i), state, config, countryName, groupName);
            }

            _window.Show();
        }

        public void Press(int index)
        {
            if (index >= 0 && index < _choices.Length)
                UiSubmit.TryPress(_choices[index]);
        }

        private string ChoiceKey(int index) => ControlBindings.Display(_input, ControlAction.Choice1 + index);

        private void Choose(int index)
        {
            if (_current == null || index >= _current.Choices.Count || !_window.AcceptsInput)
                return;

            var choice = _current.Choices[index];
            _current = null;
            _window.Hide();
            Chosen?.Invoke(choice);
        }

        private static string Describe(EventChoice choice, string key, GameState state, BalanceConfig config, Func<string, string> countryName, Func<string, string> groupName)
        {
            var effect = EventRules.Outcome(state, choice, config);
            var effects = new List<string>();
            if (choice.NeedsArmy)
                effects.Add(EventTexts.ArmyCheck(Format.Points(EventRules.CheckStrength(state, choice, config)), Format.Points(choice.RequiredArmy), EventRules.Passes(state, choice, config)));
            if (effect.TreasuryBillions != 0d)
                effects.Add(EventTexts.Treasury(Format.SignedMoney(effect.TreasuryBillions)));
            if (effect.Approval != 0f)
                effects.Add(EventTexts.Approval(Format.SignedInt(Mathf.RoundToInt(effect.Approval))));
            if (effect.Army != 0f)
                effects.Add(EventTexts.Army(Format.SignedInt(Mathf.RoundToInt(effect.Army))));
            if (effect.GdpPercent != 0f)
                effects.Add(EventTexts.Gdp(Format.SignedPoints(effect.GdpPercent)));
            if (effect.Relation != 0 && !string.IsNullOrEmpty(choice.RelationCountryId))
                effects.Add(EventTexts.Named(countryName(choice.RelationCountryId), Format.SignedInt(effect.Relation)));
            if (effect.GroupShift != 0f && !string.IsNullOrEmpty(choice.GroupId))
                effects.Add(EventTexts.Named(groupName(choice.GroupId), Format.SignedInt(Mathf.RoundToInt(effect.GroupShift))));
            if (effect.InflationPoints != 0f)
                effects.Add(EventTexts.Inflation(Format.SignedPoints(effect.InflationPoints)));
            if (effect.UnemploymentPoints != 0f)
                effects.Add(EventTexts.Unemployment(Format.SignedPoints(effect.UnemploymentPoints)));
            if (choice.FollowUp != null)
                effects.Add(EventTexts.FollowUp(EventRules.FollowUpMonth(state.Month, choice.FollowUpMonths, config) - state.Month));

            return $"{KeyHint.Compose(choice.Label, key)}\n<size=80%><alpha=#CC>{string.Join(EventTexts.Separator, effects)}";
        }
    }
}
