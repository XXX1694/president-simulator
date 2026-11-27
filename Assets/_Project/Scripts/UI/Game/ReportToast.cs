using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ReportToast : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _body;
        [SerializeField, Min(0.1f)] private float _visibleSeconds = 3.2f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.25f;

        private int _showId;

        private void Awake() => _group.alpha = 0f;

        public void ShowReport(MonthReport report, string date)
        {
            var body = $"ВВП {Format.SignedMoney(report.GdpDelta)}   ·   Казна {Format.SignedMoney(report.TreasuryDelta)}   ·   Рейтинг {Format.SignedPoints(report.ApprovalDelta)}";
            var title = string.IsNullOrEmpty(report.CompletedTech) ? date : $"Изучено: {report.CompletedTech}";
            Show(title, body);
        }

        public void Show(string title, string body)
        {
            _title.text = title;
            _body.text = body;
            _ = Run(++_showId);
        }

        public void Hide()
        {
            _showId++;
            _group.alpha = 0f;
        }

        private async Awaitable Run(int id)
        {
            await Fade(id, 1f);
            await Awaitable.WaitForSecondsAsync(_visibleSeconds);
            if (id == _showId && this != null)
                await Fade(id, 0f);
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
