using System;
using System.Collections.Generic;
using PresidentSimulator.Audio;
using PresidentSimulator.Laws;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class LawsPanel : MonoBehaviour
    {
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private ActionButton[] _rows = Array.Empty<ActionButton>();
        [SerializeField] private TMP_Text _note;

        private GameState _state;
        private IReadOnlyList<LawDefinition> _laws;

        public event Action Changed;

        private void Awake()
        {
            for (var i = 0; i < _rows.Length; i++)
            {
                var index = i;
                _rows[i].Clicked += () => Enact(index);
            }
        }

        public void Bind(GameState state, IReadOnlyList<LawDefinition> laws)
        {
            _state = state;
            _laws = laws;
            for (var i = 0; i < _rows.Length; i++)
            {
                var law = i < laws.Count ? laws[i] : null;
                if (law == null)
                {
                    _rows[i].Hide();
                    continue;
                }

                var enacted = LawRules.IsEnacted(state, law);
                _rows[i].Show(law.Title, LawTexts.Detail(state, law, enacted), LawRules.CanEnact(state, law, _balance), enacted);
            }

            var wait = LawRules.MonthsUntilNext(state, _balance);
            _note.text = wait > 0 ? $"Следующий закон через {wait} мес." : $"Один закон раз в {_balance.LawIntervalMonths} мес.";
        }

        private void Enact(int index)
        {
            if (_state == null || _laws == null || index >= _laws.Count)
                return;
            if (!LawRules.TryEnact(_state, _laws[index], _balance))
                return;

            AudioDirector.Play(SoundId.Confirm);
            Changed?.Invoke();
        }
    }
}
