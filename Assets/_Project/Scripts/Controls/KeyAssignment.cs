namespace PresidentSimulator.Controls
{
    public readonly struct KeyAssignment
    {
        public KeyAssignment(KeyAssignStatus status, ControlAction other, string otherPath)
        {
            Status = status;
            Other = other;
            OtherPath = otherPath;
        }

        public KeyAssignStatus Status { get; }
        public ControlAction Other { get; }
        public string OtherPath { get; }

        public bool Changed => Status is KeyAssignStatus.Assigned or KeyAssignStatus.Swapped;
    }
}
