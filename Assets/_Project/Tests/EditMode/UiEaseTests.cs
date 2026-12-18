using NUnit.Framework;
using PresidentSimulator.UI;

namespace PresidentSimulator.Tests
{
    public sealed class UiEaseTests
    {
        private const float Tolerance = 0.0001f;
        private const float Overshoot = 1.2f;
        private const float Period = 2f;
        private const float Step = 0.05f;
        private const float Duration = 0.3f;

        [Test]
        public void OutCubic_StartsAtZeroAndEndsAtOne()
        {
            Assert.AreEqual(0f, UiEase.OutCubic(0f), Tolerance);
            Assert.AreEqual(1f, UiEase.OutCubic(1f), Tolerance);
            Assert.Greater(UiEase.OutCubic(0.5f), 0.5f);
        }

        [Test]
        public void OutCubic_ClampsOutsideTheRange()
        {
            Assert.AreEqual(0f, UiEase.OutCubic(-1f), Tolerance);
            Assert.AreEqual(1f, UiEase.OutCubic(2f), Tolerance);
        }

        [Test]
        public void OutBack_OvershootsBeforeSettling()
        {
            Assert.AreEqual(0f, UiEase.OutBack(0f, Overshoot), Tolerance);
            Assert.AreEqual(1f, UiEase.OutBack(1f, Overshoot), Tolerance);
            Assert.Greater(UiEase.OutBack(0.8f, Overshoot), 1f);
        }

        [Test]
        public void Breath_GoesFromRestToPeakAndBack()
        {
            Assert.AreEqual(0f, UiEase.Breath(0f, Period), Tolerance);
            Assert.AreEqual(1f, UiEase.Breath(Period / 2f, Period), Tolerance);
            Assert.AreEqual(0f, UiEase.Breath(Period, Period), Tolerance);
        }

        [Test]
        public void Stagger_StartsEachItemOneStepLater()
        {
            Assert.AreEqual(0f, UiEase.Stagger(Step, 1, Step, Duration), Tolerance);
            Assert.AreEqual(0.5f, UiEase.Stagger(Step + Duration / 2f, 1, Step, Duration), Tolerance);
            Assert.AreEqual(1f, UiEase.Stagger(Step * 3f + Duration, 3, Step, Duration), Tolerance);
        }

        [Test]
        public void Loop_WrapsAroundThePeriod()
        {
            Assert.AreEqual(0.25f, UiEase.Loop(Period * 1.25f, Period), Tolerance);
        }
    }
}
