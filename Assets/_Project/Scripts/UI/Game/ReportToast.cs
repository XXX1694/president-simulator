using System;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ReportToast : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _body;
        [SerializeField, Min(0.1f)] private float _visibleSeconds = 3.2f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.25f;

        private int _showId;
        private bool _isReport;

        public event Action ReportClicked;

        private void Awake()
        {
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
        }

        public void ShowReport(MonthReport report, string date)
        {
            var body = SummaryTexts.Toast(Format.SignedMoney(report.GdpDelta), Format.SignedMoney(report.TreasuryDelta), Format.SignedPoints(report.ApprovalDelta));
            var title = string.IsNullOrEmpty(report.CompletedTech) ? date : JournalTexts.Technology(report.CompletedTech);
            Show(title, body);
            _isReport = true;
            _group.blocksRaycasts = true;
        }

        public void Show(string title, string body)
        {
            _title.text = title;
            _body.text = body;
            _isReport = false;
            _group.blocksRaycasts = false;
            _ = Run(++_showId);
        }

        public void Hide()
        {
            _showId++;
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_isReport)
                return;

            Hide();
            ReportClicked?.Invoke();
        }

        private async Awaitable Run(int id)
        {
            await Fade(id, 1f);
            await Awaitable.WaitForSecondsAsync(_visibleSeconds);
            if (id != _showId || this == null)
                return;

            await Fade(id, 0f);
            if (id == _showId && this != null)
                _group.blocksRaycasts = false;
        }

        private async Awaitable Fade(int id, float target)
        {
            var start = _group.alpha;
            var elapsed = 0f;
            while (elapsed < _fadeSeconds && id == _showId && this != null)
            {
                elapsed += Time.unscaledDeltaTime;
                _group.alpha = Mathf.Lerp(start, target, elapsed / _fadeSeconds);
                await Awaitable.NextFrameAsync();
            }

            if (id == _showId && this != null)
                _group.alpha = target;
        }
    }
}
