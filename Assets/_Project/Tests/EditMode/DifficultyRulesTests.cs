using NUnit.Framework;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class DifficultyRulesTests
    {
        private BalanceConfig _config;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void ApprovalOffset_NormalIsNeutral()
        {
            Assert.That(DifficultyRules.ApprovalOffset(Difficulty.Normal, _config), Is.EqualTo(0f));
        }

        [Test]
        public void ApprovalOffset_EasyAddsBonus()
        {
            Assert.That(DifficultyRules.ApprovalOffset(Difficulty.Easy, _config), Is.EqualTo(_config.EasyApprovalBonus));
            Assert.That(DifficultyRules.ApprovalOffset(Difficulty.Easy, _config), Is.GreaterThan(0f));
        }

        [Test]
        public void ApprovalOffset_HardSubtractsPenalty()
        {
            Assert.That(DifficultyRules.ApprovalOffset(Difficulty.Hard, _config), Is.EqualTo(-_config.HardApprovalPenalty));
            Assert.That(DifficultyRules.ApprovalOffset(Difficulty.Hard, _config), Is.LessThan(0f));
        }

        [Test]
        public void PressureMultiplier_NormalIsOne()
        {
            Assert.That(DifficultyRules.PressureMultiplier(Difficulty.Normal, _config), Is.EqualTo(1f));
        }

        [Test]
        public void PressureMultiplier_GrowsWithDifficulty()
        {
            var easy = DifficultyRules.PressureMultiplier(Difficulty.Easy, _config);
            var normal = DifficultyRules.PressureMultiplier(Difficulty.Normal, _config);
            var hard = DifficultyRules.PressureMultiplier(Difficulty.Hard, _config);

            Assert.That(easy, Is.LessThan(normal));
            Assert.That(normal, Is.LessThan(hard));
        }

        [Test]
        public void ApprovalOffset_ShrinksWithDifficulty()
        {
            var easy = DifficultyRules.ApprovalOffset(Difficulty.Easy, _config);
            var normal = DifficultyRules.ApprovalOffset(Difficulty.Normal, _config);
            var hard = DifficultyRules.ApprovalOffset(Difficulty.Hard, _config);

            Assert.That(easy, Is.GreaterThan(normal));
            Assert.That(normal, Is.GreaterThan(hard));
        }
    }
}
