using System;
using PresidentSimulator.Promises;
using PresidentSimulator.Records;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class EndScreen : MonoBehaviour
    {
        [SerializeField] private UiPalette _palette;
        [SerializeField] private ModalWindow _window;
        [SerializeField] private Image _cardBorder;
        [SerializeField] private Image _cardCrest;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private TMP_Text _approval;
        [SerializeField] private TMP_Text _gdp;
        [SerializeField] private TMP_Text _treasury;
        [SerializeField] private TMP_Text _record;
        [SerializeField] private TMP_Text _promise;
        [SerializeField] private Button _newTerm;
        [SerializeField] private Button _mainMenu;

        public event Action NewTermRequested;
        public event Action MainMenuRequested;

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            _newTerm.onClick.AddListener(() => Request(NewTermRequested));
            _mainMenu.onClick.AddListener(() => Request(MainMenuRequested));
        }

        public void Show(GameState state, string date, RecordEntry record, PromiseDefinition promise)
        {
            var victory = OutcomeTexts.IsVictory(state.Outcome);
            _title.text = OutcomeTexts.Title(state.Outcome);
            var tone = victory ? _palette.Gold : _palette.Negative;
            _title.color = tone;
            _cardBorder.color = tone;
            _cardCrest.color = tone;
            _description.text = Description(state);
            _date.text = date;
            _approval.text = Format.Points(state.Approval) + "%";
            _gdp.text = Format.Money(state.Gdp);
            _treasury.text = Format.Money(state.Treasury);
            _promise.text = PromiseLine(state, promise);
            _promise.color = state.PromiseEffect >= 0f ? _palette.Positive : _palette.Negative;
            _record.text = record == null ? string.Empty : $"Лучший результат: {Format.Points(record.BestApproval)}%, побед: {record.Wins}";
            _window.Show();
        }

        public void Hide() => _window.Hide();

        public void RequestNewTerm() => Request(NewTermRequested);

        private void Request(Action request)
        {
            if (_window.AcceptsInput)
                request?.Invoke();
        }

        private static string Description(GameState state)
        {
            var text = OutcomeTexts.Description(state.Outcome);
            var voted = state.Outcome is GameOutcome.Reelected or GameOutcome.LostElection;
            return voted ? $"{text} Итог выборов: {Format.Points(state.ElectionResult)}%." : text;
        }

        private static string PromiseLine(GameState state, PromiseDefinition promise)
        {
            if (promise == null || state.PromiseEffect == 0f)
                return string.Empty;

            var verdict = state.PromiseEffect > 0f ? "Обещание выполнено" : "Обещание нарушено";
            return $"{verdict}: {Format.SignedInt(Mathf.RoundToInt(state.PromiseEffect))} к рейтингу";
        }
    }
}
