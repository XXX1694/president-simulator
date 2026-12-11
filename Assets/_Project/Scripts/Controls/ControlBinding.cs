namespace PresidentSimulator.Controls
{
    public sealed class ControlBinding
    {
        public ControlBinding(ControlAction action, string actionName, string id, string defaultPath, ControlScope scope, bool rebindable)
        {
            Action = action;
            ActionName = actionName;
            Id = id;
            DefaultPath = defaultPath;
            Scope = scope;
            Rebindable = rebindable;
        }

        public ControlAction Action { get; }
        public string ActionName { get; }
        public string Id { get; }
        public string DefaultPath { get; }
        public ControlScope Scope { get; }
        public bool Rebindable { get; }

        public bool Overlaps(ControlBinding other) => (Scope & other.Scope) != 0;
    }
}
