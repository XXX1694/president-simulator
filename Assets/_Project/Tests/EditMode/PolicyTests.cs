using NUnit.Framework;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Tests
{
    public sealed class PolicyTests
    {
        [Test]
        public void Shares_AlwaysSumToOne()
        {
            var policy = new Policy { EconomyWeight = 0.2f, SocialWeight = 0.5f, DefenseWeight = 0.9f };

            var sum = policy.EconomyShare + policy.SocialShare + policy.DefenseShare;

            Assert.That(sum, Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Shares_AllWeightsZero_SplitEqually()
        {
            var policy = new Policy { EconomyWeight = 0f, SocialWeight = 0f, DefenseWeight = 0f };

            Assert.That(policy.EconomyShare, Is.EqualTo(1f / 3f).Within(1e-5f));
            Assert.That(policy.DefenseShare, Is.EqualTo(1f / 3f).Within(1e-5f));
        }

        [Test]
        public void SectorSpending_IsShareOfTotalSpending()
        {
            var policy = new Policy { SpendingRate = 0.3f, EconomyWeight = 1f, SocialWeight = 0f, DefenseWeight = 0f };

            Assert.That(policy.EconomySpending, Is.EqualTo(0.3f).Within(1e-5f));
            Assert.That(policy.SocialSpending, Is.EqualTo(0f));
        }
    }
}
