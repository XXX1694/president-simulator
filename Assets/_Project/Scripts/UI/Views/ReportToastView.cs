using PresidentSimulator.Simulation;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class ReportToastView
    {
        private const string VisibleClassName = "toast--visible";
        private const long VisibleMilliseconds = 3200;

        private readonly VisualElement _root;
        private readonly Label _title;
        private readonly Label _body;
        private IVisualElementScheduledItem _hideTask;

        public ReportToastView(VisualElement root)
        {
            _root = root;
            _title = root.Q<Label>("toast-title");
            _body = root.Q<Label>("toast-body");
        }

        public void ShowReport(MonthReport report, string date)
        {
            var body = $"GDP {Format.SignedMoney(report.GdpDelta)}   ·   Treasury {Format.SignedMoney(report.TreasuryDelta)}   ·   Approval {Format.SignedPoints(report.ApprovalDelta)}";
            Show(date, body);
        }

        public void Show(string title, string body)
        {
            _title.text = title;
            _body.text = body;
            _root.AddToClassList(VisibleClassName);
            _hideTask?.Pause();
            _hideTask = _root.schedule.Execute(Hide).StartingIn(VisibleMilliseconds);
        }

        public void Hide()
        {
            _hideTask?.Pause();
            _root.RemoveFromClassList(VisibleClassName);
        }
    }
}
