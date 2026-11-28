namespace PresidentSimulator.Alerts
{
    public readonly struct Alert
    {
        public Alert(AlertSeverity severity, string text)
        {
            Severity = severity;
            Text = text;
        }

        public AlertSeverity Severity { get; }
        public string Text { get; }
    }
}
