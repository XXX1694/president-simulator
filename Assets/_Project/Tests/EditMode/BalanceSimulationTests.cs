using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using PresidentSimulator.World;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class BalanceSimulationTests
    {
        private const string DataRoot = "Assets/_Project/Data/";
        private const int Seeds = 20;
        private const int MostSeeds = 16;

        private BalanceConfig _config;
        private MapDefinition _map;
        private TechDefinition[] _techs;
        private EventDefinition[] _events;
        private PromiseDefinition[] _promises;

        [OneTimeSetUp]
        public void LoadData()
        {
            _config = AssetDatabase.LoadAssetAtPath<BalanceConfig>(DataRoot + "Balance/BalanceConfig.asset");
            _map = AssetDatabase.LoadAssetAtPath<MapDefinition>(DataRoot + "World/CentralAsiaMap.asset");
            _techs = LoadAll<TechDefinition>("Technology").OrderBy(tech => tech.Cost).ThenBy(tech => tech.Id).ToArray();
            _events = LoadAll<EventDefinition>("Events").OrderBy(item => item.Id).ToArray();
            _promises = LoadAll<PromiseDefinition>("Promises").OrderBy(item => item.Id).ToArray();
        }

        [Test]
        public void Passive_LosesElection()
        {
            var wins = Count(Run(Passive), GameOutcome.Reelected);

            Assert.That(wins, Is.LessThanOrEqualTo(Seeds / 4));
        }

        [Test]
        public void Engaged_IsReelected()
        {
            Assert.That(Count(Run(Engaged), GameOutcome.Reelected), Is.GreaterThanOrEqualTo(MostSeeds));
        }

        [Test]
        public void Populist_Collapses()
        {
            var results = Run(Populist);

            Assert.That(Count(results, GameOutcome.Bankrupt) + Count(results, GameOutcome.Ousted), Is.EqualTo(Seeds));
            Assert.That(Count(results, GameOutcome.Bankrupt), Is.GreaterThan(Seeds / 2));
        }

        [Test]
        public void Austerity_IsOusted()
        {
            Assert.That(Count(Run(Austerity), GameOutcome.Ousted), Is.GreaterThanOrEqualTo(MostSeeds));
        }

        [Test]
        public void PressureSpam_DoesNotWin()
        {
            Assert.That(Count(Run(PressureSpam), GameOutcome.Reelected), Is.LessThanOrEqualTo(Seeds - MostSeeds));
        }

        [Test]
        public void LateSplurge_IsNotReliable()
        {
            Assert.That(Count(Run(LateSplurge), GameOutcome.Reelected), Is.LessThan(MostSeeds));
        }

        [Test]
        public void GrowthOnly_IsNotReliable()
        {
            Assert.That(Count(Run(GrowthOnly), GameOutcome.Reelected), Is.LessThan(MostSeeds));
        }

        [Test]
        public void Engaged_OnHard_IsNotGuaranteed()
        {
            Assert.That(Count(Run(Engaged, Difficulty.Hard), GameOutcome.Reelected), Is.LessThan(Seeds));
        }

        [Test]
        public void Passive_OnEasy_CanWin()
        {
            Assert.That(Count(Run(Passive, Difficulty.Easy), GameOutcome.Reelected), Is.GreaterThan(Seeds / 2));
        }

        [Test]
        public void EveryPlayableCountry_CanBeWonAndLost()
        {
            foreach (var country in _map.PlayableCountries())
            {
                Assert.That(Count(Run(Engaged, Difficulty.Normal, country), GameOutcome.Reelected), Is.GreaterThanOrEqualTo(Seeds / 2), country.Id + " engaged");
                Assert.That(Count(Run(Passive, Difficulty.Normal, country), GameOutcome.Reelected), Is.LessThan(Seeds / 2), country.Id + " passive");
            }
        }

        [Test]
        public void Report()
        {
            var strategies = new (string Name, Action<GameState, TermSimulator> Play)[]
            {
                ("Passive", Passive), ("Engaged", Engaged), ("Populist", Populist), ("Austerity", Austerity),
                ("PressureSpam", PressureSpam), ("LateSplurge", LateSplurge), ("GrowthOnly", GrowthOnly), ("NoDefense", NoDefense)
            };
            var text = new StringBuilder("BALANCE strategy | win lost bankrupt ousted | approval | treasury | gdp | months\n");
            foreach (var difficulty in new[] { Difficulty.Easy, Difficulty.Hard })
            {
                var results = Run(Engaged, difficulty);
                var passive = Run(Passive, difficulty);
                text.AppendLine($"BALANCE {difficulty,-12} | engaged wins {Count(results, GameOutcome.Reelected)} approval {results.Average(s => s.Approval):0.0} | passive wins {Count(passive, GameOutcome.Reelected)} approval {passive.Average(s => s.Approval):0.0}");
            }

            foreach (var country in _map.PlayableCountries())
            {
                var engaged = Run(Engaged, Difficulty.Normal, country);
                var passive = Run(Passive, Difficulty.Normal, country);
                text.AppendLine($"BALANCE {country.Id,-12} | engaged wins {Count(engaged, GameOutcome.Reelected)} approval {engaged.Average(s => s.Approval):0.0} | passive wins {Count(passive, GameOutcome.Reelected)} approval {passive.Average(s => s.Approval):0.0}");
            }

            foreach (var (name, play) in strategies)
            {
                var results = Run(play);
                text.AppendLine($"BALANCE {name,-12} | {Count(results, GameOutcome.Reelected),2} {Count(results, GameOutcome.LostElection),2} {Count(results, GameOutcome.Bankrupt),2} {Count(results, GameOutcome.Ousted),2} | {results.Average(s => s.Approval):0.0} | {results.Average(s => s.Treasury):0.0} | {results.Average(s => s.Gdp):0.0} | {results.Average(s => s.Month):0.0}");
            }

            Debug.Log(text.ToString());
        }

        private List<GameState> Run(Action<GameState, TermSimulator> play, Difficulty difficulty = Difficulty.Normal, CountryDefinition country = null)
        {
            var results = new List<GameState>();
            for (var seed = 1; seed <= Seeds; seed++)
            {
                var state = NewGameFactory.Create(country != null ? country : _map.FindCountry("KAZ"), _map.Countries, _config, seed, difficulty);
                results.Add(new TermSimulator(_config, _techs, _events, _promises, id => _map.FindCountry(id).Temperament).Run(state, play, BestChoice));
            }

            return results;
        }

        private static int Count(List<GameState> results, GameOutcome outcome) => results.Count(state => state.Outcome == outcome);

        private int BestChoice(GameState state, EventDefinition definition)
        {
            var best = 0;
            for (var i = 1; i < definition.Choices.Count; i++)
            {
                if (Score(state, definition.Choices[i]) > Score(state, definition.Choices[best]))
                    best = i;
            }

            return best;
        }

        private double Score(GameState state, EventChoice choice)
        {
            var effect = EventRules.Outcome(state, choice, _config);
            var treasury = effect.TreasuryBillions * _config.ReferenceGdpBillions / state.Gdp;
            return effect.Approval + treasury * 0.5 + effect.GdpPercent * 3 + effect.Relation * 0.1 + effect.Army * 0.2;
        }

        private static void Passive(GameState state, TermSimulator sim)
        {
        }

        private static void Engaged(GameState state, TermSimulator sim)
        {
            state.Policy.TaxRate = 0.22f;
            state.Policy.SpendingRate = 0.22f;
            state.Policy.EconomyWeight = 1f;
            state.Policy.SocialWeight = 1f;
            state.Policy.DefenseWeight = 0.6f;

            if (string.IsNullOrEmpty(state.ActiveTechId))
            {
                var next = sim.Techs.FirstOrDefault(tech => TechRules.IsAvailable(state, tech));
                if (next != null)
                    TechRules.TrySelect(state, next);
            }

            foreach (var relation in state.Relations)
            {
                if (sim.Do(state, relation, DiplomaticAction.Trade))
                    continue;
                if (!relation.HasTrade && state.Treasury > state.Gdp * 0.04)
                    sim.Do(state, relation, DiplomaticAction.Aid);
            }
        }

        private static void Populist(GameState state, TermSimulator sim)
        {
            state.Policy.TaxRate = sim.Config.MinTaxRate;
            state.Policy.SpendingRate = sim.Config.MaxSpendingRate;
            state.Policy.EconomyWeight = 0f;
            state.Policy.SocialWeight = 1f;
            state.Policy.DefenseWeight = 0f;
        }

        private static void Austerity(GameState state, TermSimulator sim)
        {
            state.Policy.TaxRate = sim.Config.MaxTaxRate;
            state.Policy.SpendingRate = sim.Config.MinSpendingRate;
        }

        private static void PressureSpam(GameState state, TermSimulator sim)
        {
            if (state.Month < sim.Config.TermLengthMonths - 24)
                return;

            foreach (var relation in state.Relations)
                sim.Do(state, relation, DiplomaticAction.Pressure);
        }

        private static void LateSplurge(GameState state, TermSimulator sim)
        {
            if (state.Month < sim.Config.TermLengthMonths - 12)
            {
                state.Policy.TaxRate = 0.24f;
                state.Policy.SpendingRate = 0.2f;
                return;
            }

            Populist(state, sim);
        }

        private static void GrowthOnly(GameState state, TermSimulator sim)
        {
            state.Policy.EconomyWeight = 1f;
            state.Policy.SocialWeight = 0f;
            state.Policy.DefenseWeight = 0f;
        }

        private static void NoDefense(GameState state, TermSimulator sim)
        {
            state.Policy.DefenseWeight = 0f;
        }

        private static IEnumerable<T> LoadAll<T>(string folder) where T : UnityEngine.Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { DataRoot + folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<T>);
        }
    }
}
