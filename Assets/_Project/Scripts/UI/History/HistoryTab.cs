using System;
using PresidentSimulator.Reports;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class HistoryTab : MonoBehaviour
    {
        [SerializeField] private HistoryMetric _metric;
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Graphic _underline;

        public event Action<HistoryMetric> Chosen;

        public HistoryMetric Metric => _metric;

        private void Awake() => _button.onClick.AddListener(() => Chosen?.Invoke(_metric));

        public void SetSelected(bool selected, Color on, Color off)
        {
            _label.color = selected ? on : off;
            _underline.enabled = selected;
        }
    }
}
