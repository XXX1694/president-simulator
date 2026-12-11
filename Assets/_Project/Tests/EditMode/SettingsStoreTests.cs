using NUnit.Framework;
using PresidentSimulator.Settings;

namespace PresidentSimulator.Tests
{
    public sealed class SettingsStoreTests
    {
        private const string SettingsWithoutGlobeProps = "{\"<MasterVolume>k__BackingField\":0.5,\"<ReducedMotion>k__BackingField\":true}";

        [Test]
        public void GlobeProps_IsOnByDefault()
        {
            Assert.That(new GameSettings().GlobeProps, Is.True);
        }

        [Test]
        public void GlobeProps_SurvivesSaveAndLoad()
        {
            var settings = new GameSettings { GlobeProps = false };

            var restored = SettingsStore.FromJson(SettingsStore.ToJson(settings));

            Assert.That(restored.GlobeProps, Is.False);
        }

        [Test]
        public void OldSettingsWithoutGlobeProps_LoadWithPropsOn()
        {
            var restored = SettingsStore.FromJson(SettingsWithoutGlobeProps);

            Assert.That(restored.MasterVolume, Is.EqualTo(0.5f));
            Assert.That(restored.ReducedMotion, Is.True);
            Assert.That(restored.GlobeProps, Is.True);
        }

        [Test]
        public void BrokenSettings_FallBackToDefaults()
        {
            var restored = SettingsStore.FromJson("{broken");

            Assert.That(restored.GlobeProps, Is.True);
            Assert.That(restored.Autosave, Is.True);
        }
    }
}
