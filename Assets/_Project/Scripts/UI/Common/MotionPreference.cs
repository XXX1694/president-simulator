using PresidentSimulator.Settings;

namespace PresidentSimulator.UI
{
    public static class MotionPreference
    {
        public static bool Reduced => SettingsService.Current.ReducedMotion;
    }
}
