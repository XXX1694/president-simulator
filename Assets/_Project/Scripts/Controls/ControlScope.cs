using System;

namespace PresidentSimulator.Controls
{
    [Flags]
    public enum ControlScope
    {
        Map = 1,
        Choice = 2,
        Always = Map | Choice
    }
}
