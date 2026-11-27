using PresidentSimulator.Simulation;

namespace PresidentSimulator.Core
{
    public static class GameSession
    {
        public static LaunchMode LaunchMode { get; set; } = LaunchMode.Continue;
        public static string CountryId { get; set; }
        public static Difficulty Difficulty { get; set; } = Difficulty.Normal;
    }
}
