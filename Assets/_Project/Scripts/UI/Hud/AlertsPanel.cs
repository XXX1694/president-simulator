using System;
using System.Collections.Generic;
using PresidentSimulator.Alerts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class AlertsPanel : MonoBehaviour
    {
        [SerializeField] private UiPalette _palette;
        [SerializeField] private AlertRow[] _rows = Array.Empty<AlertRow>();
        [SerializeField] private GameObject _empty;
        [SerializeField] private GameObject _badge;
        [SerializeField] private Graphic _badgeFill;
        [SerializeField] private TMP_Text _badgeCount;

        private IReadOnlyList<Alert> _shown = Array.Empty<Alert>();

        public event Action<Alert> Chosen;

        private void Awake()
        {
            for (var i = 0; i < _rows.Length; i++)
            {
                var index = i;
                _rows[i].Clicked += () => Choose(index);
            }
        }

        public void Bind(IReadOnlyList<Alert> alerts)
        {
            _shown = alerts;
            for (var i = 0; i < _rows.Length; i++)
            {
                if (i < alerts.Count)
                    _rows[i].Show(alerts[i].Text, Tone(alerts[i].Severity));
                else
                    _rows[i].Hide();
            }

            _empty.SetActive(alerts.Count == 0);
            var any = AlertRules.TryWorst(alerts, out var worst);
            _badge.SetActive(any);
            _badgeFill.color = Tone(worst);
            _badgeCount.text = alerts.Count.ToString();
        }

        private void Choose(int index)
        {
            if (index < _shown.Count)
                Chosen?.Invoke(_shown[index]);
        }

        private Color Tone(AlertSeverity severity) => severity switch
        {
            AlertSeverity.Danger => _palette.Negative,
            AlertSeverity.Warning => _palette.Warning,
            _ => _palette.Accent
        };
    }
}
