namespace PresidentSimulator.Alerts
{
    public readonly struct Alert
    {
        public Alert(AlertSeverity severity, string text, AlertKind kind, string subject = "")
        {
            Severity = severity;
            Text = text;
            Kind = kind;
            Subject = subject ?? string.Empty;
        }

        public AlertSeverity Severity { get; }
        public string Text { get; }
        public AlertKind Kind { get; }
        public string Subject { get; }
    }
}
