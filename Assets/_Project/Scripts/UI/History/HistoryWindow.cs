using System;
using PresidentSimulator.Reports;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class HistoryWindow : MonoBehaviour
    {
        [SerializeField] private ModalWindow _window;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private HistoryTab[] _tabs = Array.Empty<HistoryTab>();
        [SerializeField] private GameObject _summary;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private TMP_Text _range;
        [SerializeField] private HistoryChart _chart;
        [SerializeField] private Button _close;

        private GameState _state;
        private HistoryMetric _metric = HistoryMetric.Approval;

        public event Action Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public bool IsOpen => _window.IsOpen;

        public bool AcceptsInput => _window.AcceptsInput;

        private void Awake()
        {
            _close.onClick.AddListener(Hide);
            foreach (var tab in _tabs)
                tab.Chosen += Select;
        }

        public void Show(GameState state)
        {
            _state = state;
            var month = Mathf.Min(state.Month, _balance.TermLengthMonths - 1);
            _date.text = SummaryTexts.Date(GameCalendar.Format(_balance.StartYear, month), month + 1, _balance.TermLengthMonths);
            _window.Show();
            Refresh(true);
        }

        public void Hide() => _window.Hide();

        private void Select(HistoryMetric metric)
        {
            if (metric == _metric || _state == null)
                return;

            _metric = metric;
            Refresh(true);
        }

        private void Refresh(bool animate)
        {
            var series = HistoryRules.Build(_state.History, _metric, _balance);
            foreach (var tab in _tabs)
                tab.SetSelected(tab.Metric == _metric, _palette.Text, _palette.TextDim);

            _summary.SetActive(!series.IsEmpty);
            if (!series.IsEmpty)
            {
                _value.text = HistoryTexts.Value(_metric, series.Points[^1].Value);
                _range.text = HistoryTexts.Range(HistoryTexts.Value(_metric, HistoryRules.Lowest(series.Points)), HistoryTexts.Value(_metric, HistoryRules.Highest(series.Points)));
            }

            _chart.Show(series, _balance.StartYear, animate);
        }
    }
}
