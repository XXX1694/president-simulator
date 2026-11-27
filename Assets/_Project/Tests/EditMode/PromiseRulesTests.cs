using NUnit.Framework;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class PromiseRulesTests
    {
        private BalanceConfig _config;
        private PromiseDefinition _growth;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _growth = ScriptableObject.CreateInstance<PromiseDefinition>();
            var so = new SerializedObject(_growth);
            so.FindProperty("_id").stringValue = "growth";
            so.FindProperty("_kind").enumValueIndex = (int)PromiseKind.GdpGrowth;
            so.FindProperty("_target").floatValue = 0.25f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_growth);
        }

        [Test]
        public void Progress_IsShareOfTarget()
        {
            var state = new GameState { StartGdp = 100d, Gdp = 110d };

            Assert.That(PromiseRules.Progress(state, _growth), Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(PromiseRules.IsKept(state, _growth), Is.False);
        }

        [Test]
        public void ElectionEffect_KeptGivesBonus_BrokenGivesPenalty()
        {
            var kept = new GameState { StartGdp = 100d, Gdp = 130d };
            var broken = new GameState { StartGdp = 100d, Gdp = 105d };

            Assert.That(PromiseRules.ElectionEffect(kept, _growth), Is.EqualTo(_growth.Bonus));
            Assert.That(PromiseRules.ElectionEffect(broken, _growth), Is.EqualTo(-_growth.Penalty));
        }

        [Test]
        public void LastMonth_AppliesPromiseToApproval()
        {
            var resolver = new TurnResolver(_config, null, new[] { _growth });
            var state = new GameState
            {
                CountryId = "KAZ", Month = _config.TermLengthMonths - 1, StartGdp = 100d, Gdp = 200d, Treasury = 20d,
                Approval = 48f, Army = 40f, PromiseId = "growth", Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f }
            };

            resolver.Advance(state);

            Assert.That(state.PromiseEffect, Is.EqualTo(_growth.Bonus));
            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.Reelected));
        }

        [Test]
        public void NeedsChoice_OnlyAtStartWithoutPromise()
        {
            var deck = new[] { _growth };

            Assert.That(PromiseRules.NeedsChoice(new GameState(), deck), Is.True);
            Assert.That(PromiseRules.NeedsChoice(new GameState { PromiseId = "growth" }, deck), Is.False);
            Assert.That(PromiseRules.NeedsChoice(new GameState { Month = 3 }, deck), Is.False);
        }

        [Test]
        public void Offer_IsDeterministicPerSeed()
        {
            var deck = new[] { _growth };

            Assert.That(PromiseRules.Offer(new GameState { Seed = 5 }, deck), Is.EqualTo(PromiseRules.Offer(new GameState { Seed = 5 }, deck)));
        }
    }
}
