using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using PresidentSimulator.Events;
using PresidentSimulator.Laws;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using PresidentSimulator.Technology;
using PresidentSimulator.World;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PresidentSimulator.Tests
{
    [Explicit]
    public sealed class PolicySearchTests
    {
        private const string DataRoot = "Assets/_Project/Data/";
        private const string VariantsVariable = "POLICY_SEARCH_VARIANTS";
        private const int TrainFirstSeed = 1;
        private const int CheckFirstSeed = 21;
        private const int SeedCount = 20;
        private const int Passes = 2;
        private const float Better = 0.01f;
        private const int TimeoutMilliseconds = 900000;

        private enum Gene
        {
            Tax,
            Spending,
            Economy,
            Defense,
            SlumpSpending,
            BoomSpending,
            SlumpTax,
            BoomTax,
            SlumpEconomy,
            BoomEconomy,
            HotSpending,
            IdleSpending
        }

        private static readonly float[] Rates = { 0.1f, 0.11f, 0.12f, 0.13f, 0.14f, 0.15f, 0.16f, 0.17f, 0.18f, 0.19f, 0.2f, 0.21f, 0.22f, 0.23f, 0.24f };
        private static readonly float[] Weights = { 0.2f, 0.4f, 0.6f, 0.8f, 1f };
        private static readonly float[] SpendingShifts = { -0.04f, -0.02f, 0f, 0.02f, 0.04f, 0.06f, 0.08f };
        private static readonly float[] TaxShifts = { -0.04f, -0.02f, 0f, 0.02f, 0.04f };
        private static readonly float[] WeightShifts = { -0.4f, -0.2f, 0f, 0.2f, 0.4f };
        private static readonly float[] Cuts = { -0.04f, -0.02f, 0f };
        private static readonly float[] Boosts = { 0f, 0.02f, 0.04f };

        private static readonly (Gene Gene, float[] Values)[] BudgetGenes =
        {
            (Gene.Tax, Rates), (Gene.Spending, Rates), (Gene.Economy, Weights), (Gene.Defense, Weights)
        };

        private static readonly (Gene Gene, float[] Values)[] ReactionGenes =
        {
            (Gene.SlumpSpending, SpendingShifts), (Gene.BoomSpending, SpendingShifts), (Gene.SlumpTax, TaxShifts), (Gene.BoomTax, TaxShifts),
            (Gene.SlumpEconomy, WeightShifts), (Gene.BoomEconomy, WeightShifts), (Gene.HotSpending, Cuts), (Gene.IdleSpending, Boosts)
        };

        private static readonly (string Name, (string Field, float Value)[] Changes)[] Variants =
        {
            ("current", new (string, float)[0]),
            ("no debt allowance", new[] { ("_toleratedDebt", 0f) }),
            ("weak slump stimulus", new[] { ("_slumpStimulusBoost", 3f) }),
            ("narrow market swing", new[] { ("_marketGrowthSwing", 0.02f) }),
            ("outlook 25", new[] { ("_electionOutlookWeight", 0.25f) }),
            ("outlook 40", new[] { ("_electionOutlookWeight", 0.4f) })
        };

        private BalanceConfig _config;
        private MapDefinition _map;
        private TechDefinition[] _techs;
        private EventDefinition[] _events;
        private PromiseDefinition[] _promises;
        private LawDefinition[] _laws;
        private SocialGroupDefinition[] _groups;

        [OneTimeSetUp]
        public void LoadData()
        {
            _config = AssetDatabase.LoadAssetAtPath<BalanceConfig>(DataRoot + "Balance/BalanceConfig.asset");
            _map = AssetDatabase.LoadAssetAtPath<MapDefinition>(DataRoot + "World/CentralAsiaMap.asset");
            _techs = LoadAll<TechDefinition>("Technology").OrderBy(tech => tech.Cost).ThenBy(tech => tech.Id).ToArray();
            _events = LoadAll<EventDefinition>("Events").OrderBy(item => item.Id).ToArray();
            _promises = LoadAll<PromiseDefinition>("Promises").OrderBy(item => item.Id).ToArray();
            _laws = LoadAll<LawDefinition>("Laws").OrderBy(item => item.Id).ToArray();
            _groups = LoadAll<SocialGroupDefinition>("Society").OrderBy(item => item.Id).ToArray();
        }

        [Test]
        [Timeout(TimeoutMilliseconds)]
        public void BestFixedBudget_AgainstBestReactingBudget()
        {
            var wanted = (Environment.GetEnvironmentVariable(VariantsVariable) ?? string.Empty).Split(',').Where(name => name.Length > 0).ToArray();
            var text = new StringBuilder("SEARCH variant | plan | train vote wins | check vote wins | normal check wins | genes\n");
            foreach (var (name, changes) in Variants)
            {
                if (wanted.Length > 0 && !wanted.Contains(name))
                    continue;

                var config = Object.Instantiate(_config);
                foreach (var (field, value) in changes)
                    Set(config, field, value);

                var simple = Plan(0.22f, 0.22f, 1f, 0.6f);
                var steady = Climb(config, Plan(0.15f, 0.15f, 0.6f, 0.6f), BudgetGenes);
                var reacting = Climb(config, Climb(config, steady, ReactionGenes), BudgetGenes.Concat(ReactionGenes).ToArray());
                var stripped = Climb(config, WithoutReactions(reacting), BudgetGenes);
                if (Evaluate(config, stripped, TrainFirstSeed, Difficulty.Hard).Vote > Evaluate(config, steady, TrainFirstSeed, Difficulty.Hard).Vote)
                    steady = stripped;
                text.AppendLine(Line(name, "simple", config, simple));
                text.AppendLine(Line(name, "fixed", config, steady));
                text.AppendLine(Line(name, "reacting", config, reacting));
                Object.DestroyImmediate(config);
            }

            Debug.Log(text.ToString());
        }

        private float[] Climb(BalanceConfig config, float[] start, (Gene Gene, float[] Values)[] genes)
        {
            var best = (float[])start.Clone();
            var bestScore = Evaluate(config, best, TrainFirstSeed, Difficulty.Hard).Vote;
            for (var pass = 0; pass < Passes; pass++)
            {
                foreach (var (gene, values) in genes)
                {
                    foreach (var value in values)
                    {
                        if (Mathf.Approximately(value, best[(int)gene]))
                            continue;

                        var candidate = (float[])best.Clone();
                        candidate[(int)gene] = value;
                        var score = Evaluate(config, candidate, TrainFirstSeed, Difficulty.Hard).Vote;
                        if (score <= bestScore + Better)
                            continue;

                        best = candidate;
                        bestScore = score;
                    }
                }
            }

            return best;
        }

        private (float Vote, int Wins, int Failed) Evaluate(BalanceConfig config, float[] genes, int firstSeed, Difficulty difficulty)
        {
            var vote = 0f;
            var wins = 0;
            var failed = 0;
            var games = 0;
            foreach (var country in _map.PlayableCountries())
            {
                for (var seed = firstSeed; seed < firstSeed + SeedCount; seed++)
                {
                    var state = NewGameFactory.Create(country, _map.Countries, config, seed, difficulty, _groups);
                    var sim = new TermSimulator(config, _techs, _events, _promises, id => _map.FindCountry(id).Temperament, _laws, _groups);
                    sim.Run(state, (current, term) => Play(current, term, genes), (current, definition) => BalanceSimulationTests.BestChoice(current, definition, config), BalanceSimulationTests.SafePromise);
                    games++;
                    if (state.Outcome == GameOutcome.Reelected)
                        wins++;
                    if (state.Month < config.TermLengthMonths)
                        failed++;
                    else
                        vote += state.ElectionResult;
                }
            }

            return (vote / games, wins, failed);
        }

        private static void Play(GameState state, TermSimulator sim, float[] genes)
        {
            BalanceSimulationTests.EngagedPlus(state, sim);
            var config = sim.Config;
            var tax = genes[(int)Gene.Tax];
            var spending = genes[(int)Gene.Spending];
            var economy = genes[(int)Gene.Economy];
            if (state.MarketIndex < -config.MarketPhaseThreshold)
            {
                tax += genes[(int)Gene.SlumpTax];
                spending += genes[(int)Gene.SlumpSpending];
                economy += genes[(int)Gene.SlumpEconomy];
            }
            else if (state.MarketIndex > config.MarketPhaseThreshold)
            {
                tax += genes[(int)Gene.BoomTax];
                spending += genes[(int)Gene.BoomSpending];
                economy += genes[(int)Gene.BoomEconomy];
            }

            if (state.Inflation > config.ToleratedInflation)
                spending += genes[(int)Gene.HotSpending];
            if (state.Unemployment > config.ToleratedUnemployment)
                spending += genes[(int)Gene.IdleSpending];

            state.Policy.TaxRate = tax;
            state.Policy.SpendingRate = spending;
            state.Policy.EconomyWeight = Mathf.Clamp01(economy);
            state.Policy.SocialWeight = 1f;
            state.Policy.DefenseWeight = genes[(int)Gene.Defense];
        }

        private string Line(string variant, string plan, BalanceConfig config, float[] genes)
        {
            var train = Evaluate(config, genes, TrainFirstSeed, Difficulty.Hard);
            var check = Evaluate(config, genes, CheckFirstSeed, Difficulty.Hard);
            var normal = Evaluate(config, genes, CheckFirstSeed, Difficulty.Normal);
            var names = Enum.GetNames(typeof(Gene));
            var shown = string.Join(" ", genes.Select((value, index) => (value, index)).Where(pair => pair.index < BudgetGenes.Length || pair.value != 0f).Select(pair => $"{names[pair.index]}={pair.value:0.##}"));
            return $"SEARCH {variant} | {plan} | {train.Vote:0.0} {train.Wins} failed {train.Failed} | {check.Vote:0.0} {check.Wins} failed {check.Failed} | {normal.Wins} | {shown}";
        }

        private static float[] WithoutReactions(float[] genes)
        {
            var result = (float[])genes.Clone();
            foreach (var (gene, _) in ReactionGenes)
                result[(int)gene] = 0f;
            return result;
        }

        private static float[] Plan(float tax, float spending, float economy, float defense)
        {
            var genes = new float[Enum.GetValues(typeof(Gene)).Length];
            genes[(int)Gene.Tax] = tax;
            genes[(int)Gene.Spending] = spending;
            genes[(int)Gene.Economy] = economy;
            genes[(int)Gene.Defense] = defense;
            return genes;
        }

        private static void Set(BalanceConfig config, string field, float value)
        {
            var info = typeof(BalanceConfig).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(info, Is.Not.Null, field);
            info.SetValue(config, Convert.ChangeType(value, info.FieldType));
        }

        private static T[] LoadAll<T>(string folder) where T : Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { DataRoot + folder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToArray();
        }
    }
}
