using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Laws;
using PresidentSimulator.Military;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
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
        private const int SpamLosses = 15;
        private const int LawCount = 6;
        private const double SafeReserveShare = 0.03d;
        private const int HoardMonths = 34;
        private const int HolidayMonths = 12;
        private const int BurstMonths = 3;
        private const int GiftMonths = 6;
        private const float ModestGiftTax = 0.14f;
        private const float YearGiftTax = 0.17f;
        private const float GiftSpending = 0.3f;
        private const float GiftSideWeight = 0.3f;

        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense)[] YearPlans =
        {
            (0.3f, 0.19f, 1f, 0f, 0.3f),
            (0.27f, 0.13f, 1f, 0f, 0.3f),
            (0.25f, 0.19f, 0f, 0.3f, 0.3f),
            (0.14f, 0.2f, 0.3f, 1f, 0.6f)
        };

        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense)[] TunedPlans =
        {
            (0.22f, 0.22f, 0.6f, 1f, 0.6f),
            (0.22f, 0.19f, 1f, 1f, 0.6f),
            (0.22f, 0.2f, 0.6f, 1f, 0.3f),
            (0.22f, 0.22f, 1f, 1f, 0.3f),
            (0.15f, 0.23f, 1f, 1f, 0.3f),
            (0.05f, 0.26f, 1f, 1f, 0.3f)
        };
        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense)[] DebtTailPlans =
        {
            (0.16f, 0.16f, 0.6f, 1f, 0.4f),
            (0.18f, 0.15f, 0.2f, 0.6f, 0.3f),
            (0.17f, 0.16f, 0.2f, 1f, 0.4f),
            (0.14f, 0.16f, 0.2f, 1f, 0.4f),
            (0.14f, 0.21f, 0.3f, 0.3f, 0f)
        };
        private const int DebtTailLoanMonth = 24;

        private static readonly (int FromMonth, float Tax, float Spending, float Economy, float Social, float Defense)[] BestSteadySchedule =
        {
            (0, 0.18f, 0.16f, 0.6f, 0.3f, 0.3f),
            (10, 0.18f, 0.15f, 0.2f, 0.6f, 0.3f),
            (20, 0.18f, 0.17f, 0.2f, 0.6f, 0.3f),
            (30, 0.14f, 0.16f, 0.2f, 1f, 0.4f),
            (40, 0.13f, 0.17f, 0.3f, 1f, 0.4f),
            (46, 0.14f, 0.21f, 0.3f, 0.3f, 0f)
        };
        private const int BestSteadyLoanMonth = 12;

        private static readonly (int FromMonth, float Tax, float Spending, float Economy, float Social, float Defense)[] BestReactingSchedule =
        {
            (0, 0.27f, 0.19f, 1f, 0.6f, 0.6f),
            (10, 0.23f, 0.18f, 0.3f, 1f, 0.3f),
            (20, 0.23f, 0.19f, 0.6f, 1f, 0.3f),
            (30, 0.16f, 0.19f, 0.3f, 1f, 0.6f)
        };
        private const int BestReactingLoanMonth = 18;

        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense)[] HardSteadySegments =
        {
            (0.15f, 0.13f, 0.2f, 0.6f, 0.4f), (0.15f, 0.13f, 0.2f, 0.6f, 0.3f), (0.15f, 0.14f, 0f, 1f, 0.4f),
            (0.15f, 0.16f, 0.2f, 1f, 0.4f), (0.11f, 0.17f, 0.3f, 1f, 0.3f), (0.11f, 0.17f, 0.3f, 1f, 0.3f)
        };
        private const int HardSteadyTailMonth = 40;
        private const int HardSteadyLoanMonth = 24;

        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense)[] HardReactingSegments =
        {
            (0.18f, 0.14f, 0.6f, 0.3f, 0.3f), (0.19f, 0.16f, 0.6f, 0.3f, 0.3f), (0.18f, 0.17f, 0.2f, 0.6f, 0.3f),
            (0.14f, 0.16f, 0.3f, 1f, 0.3f), (0.14f, 0.16f, 0.3f, 1f, 0.3f), (0.11f, 0.17f, 0.3f, 1f, 0.3f)
        };
        private const int HardReactingTailMonth = 42;
        private const int HardReactingLoanMonth = 12;
        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense) HardReactingSlump = (-0.02f, 0.01f, 0f, 0f, 0f);
        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense) HardReactingBoom = (0f, -0.02f, -0.4f, 0f, 0f);

        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense)[] HarderSteadySegments =
        {
            (0.17f, 0.16f, 0.6f, 0.6f, 0.3f), (0.17f, 0.15f, 0f, 0.6f, 0.3f), (0.17f, 0.15f, 0f, 0.6f, 0.3f),
            (0.14f, 0.15f, 0.2f, 1f, 0.3f), (0.14f, 0.17f, 0.2f, 1f, 0.4f), (0.1f, 0.18f, 0.3f, 1f, 0.3f)
        };
        private const int HarderSteadyTailMonth = 47;
        private const int HarderSteadyLoanMonth = 12;

        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense)[] HarderReactingSegments =
        {
            (0.26f, 0.2f, 1f, 0.6f, 0.3f), (0.22f, 0.18f, 0.3f, 0.3f, 0.3f), (0.18f, 0.16f, 0.3f, 1f, 0.3f),
            (0.15f, 0.13f, 0.3f, 0.3f, 0.3f), (0.16f, 0.17f, 0.3f, 0.6f, 1f), (0.16f, 0.19f, 0.3f, 1f, 0.6f)
        };
        private const int HarderReactingTailMonth = 30;
        private const int HarderReactingLoanMonth = 18;
        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense) HarderReactingSlump = (-0.05f, 0.01f, -0.2f, 0.4f, 0f);
        private static readonly (float Tax, float Spending, float Economy, float Social, float Defense) HarderReactingBoom = (0.01f, -0.01f, -0.6f, 0.6f, 0.2f);
        private const int TunedSegmentMonths = 10;
        private const int TunedTailMonth = 44;
        private const int TunedLoanMonth = 6;
        private const float SmallStateRate = 0.15f;
        private const float SmallStateSideWeight = 0.6f;
        private const float GoodTax = 0.15f;
        private const float GoodSpending = 0.16f;
        private const float GoodEconomyWeight = 0.2f;
        private const float GoodDefenseWeight = 0.4f;
        private const float SlumpSpendingRise = 0.04f;
        private const float BoomSpendingCut = 0.02f;
        private const float CycleEconomyShift = 0.4f;
        private const float DeepTaxCut = 0.08f;
        private const float MildTaxCut = 0.05f;
        private const float GiftSpendingRise = 0.08f;
        private const float GiftOtherWeight = 0.1f;
        private const float UnemploymentSpendingRise = 0.02f;
        private const int LongRunSeeds = 100;
        private const int ReportTimeoutMilliseconds = 600000;
        private const int Hundred = 100;
        private const int ReactionEdge = 10;
        private const int SteadyWinsOnHard = 78;
        private const int ReactingWinsOnHard = 57;
        private const int StaticWinsOnHard = 20;
        private const int GiftWinsOnHard = 10;
        private const int GiftGap = 10;
        private const int GiftEdge = 8;
        private const int TailEdge = 6;
        private const float ReactingMargin = 1.5f;
        private const int ReactionShareOfWins = 2;
        private const int SimpleGiftEdge = 8;
        private const int ScheduleWinsOnHard = 5;
        private const int MoodMonthsShare = 5;
        private const int GroupEventsPerHundredGames = 125;
        private const int HolidayWinsOnHard = 10;
        private const int HolidayGap = 15;
        private const int ReactingWinsOnNormal = 95;
        private const int HoardWins = 13;
        private const int HoardWinsOnHard = 5;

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
        public void HoardThenSplurge_IsNotReliable()
        {
            Assert.That(Count(Run(HoardThenSplurge), GameOutcome.Reelected), Is.LessThanOrEqualTo(HoardWins));
            Assert.That(Count(Run(HoardThenSplurge, Difficulty.Hard), GameOutcome.Reelected), Is.LessThanOrEqualTo(HoardWinsOnHard));
        }

        [Test]
        public void TechAndTrade_OnHard_IsNotReliable()
        {
            Assert.That(Count(Run(TechAndTrade, Difficulty.Hard), GameOutcome.Reelected), Is.LessThan(MostSeeds));
        }

        [Test]
        public void UntunedPlans_OnHard_LoseMoreOftenThanWin()
        {
            Assert.That(WinsPerHundred(RunWide(Engaged, Difficulty.Hard)), Is.LessThanOrEqualTo(StaticWinsOnHard));
            Assert.That(WinsPerHundred(RunWide(EngagedPlus, Difficulty.Hard)), Is.LessThanOrEqualTo(StaticWinsOnHard));
            Assert.That(WinsPerHundred(RunWide(TechAndTrade, Difficulty.Hard)), Is.LessThanOrEqualTo(StaticWinsOnHard));
            Assert.That(WinsPerHundred(RunWide(EngagedPlus, Difficulty.Hard, null, SafePromise)), Is.LessThanOrEqualTo(StaticWinsOnHard));
        }

        [Test]
        public void FourYearSchedule_IsNotReliableOnHard()
        {
            Assert.That(WinsPerHundred(RunWide(YearPlan, Difficulty.Hard)), Is.LessThanOrEqualTo(ScheduleWinsOnHard));
            Assert.That(WinsPerHundred(RunWide(YearPlan, Difficulty.Hard, null, SafePromise)), Is.LessThanOrEqualTo(ScheduleWinsOnHard));
        }

        [Test]
        public void FollowingTheMarket_BeatsTheSameBudgetOnHard()
        {
            var pairs = new (Action<GameState, TermSimulator> Steady, Action<GameState, TermSimulator> Reacting, Func<List<PromiseDefinition>, PromiseDefinition> Promise)[]
            {
                (GoodBudget, GoodBudgetFollowingMarket, SafePromise),
                (DebtTailScheduleWithoutTail, DebtTailScheduleWithoutTailFollowingMarket, SciencePromise),
                (BestSteady, BestSteadyFollowingMarket, SafePromise)
            };
            foreach (var (steady, reacting, promise) in pairs)
            {
                var without = RunWide(steady, Difficulty.Hard, null, promise, LongRunSeeds);
                var with = RunWide(reacting, Difficulty.Hard, null, promise, LongRunSeeds);
                var edge = ReactionEdge * without.Count / Hundred;

                Assert.That(Count(with, GameOutcome.Reelected), Is.GreaterThanOrEqualTo(Count(without, GameOutcome.Reelected) + edge), steady.Method.Name);
            }
        }

        [Test]
        public void OnHard_BestReactingPlanWinsMoreOftenThanAnyKnownPlanWithoutReaction()
        {
            var steady = new (Action<GameState, TermSimulator> Play, Func<List<PromiseDefinition>, PromiseDefinition> Promise)[]
            {
                (HardSteady, SafePromise), (HarderSteady, FriendsPromise), (BestSteady, SafePromise), (GoodBudget, SafePromise),
                (SmallState, SafePromise), (DebtTailScheduleWithoutTail, SciencePromise), (DebtTailSchedule, SciencePromise)
            };
            var reacting = new (Action<GameState, TermSimulator> Play, Func<List<PromiseDefinition>, PromiseDefinition> Promise)[]
            {
                (HardReacting, SafePromise), (HarderReacting, ArmyPromise), (BestReacting, ArmyPromise), (GoodBudgetFollowingMarket, SafePromise), (BestSteadyFollowingMarket, SafePromise)
            };
            var bestSteady = steady.Max(plan => WinsPerHundred(RunWide(plan.Play, Difficulty.Hard, null, plan.Promise, LongRunSeeds)));

            Assert.That(bestSteady, Is.LessThanOrEqualTo(SteadyWinsOnHard));
            var wins = reacting.Select(plan => WinsPerHundred(RunWide(plan.Play, Difficulty.Hard, null, plan.Promise, LongRunSeeds))).ToArray();
            Assert.That(wins.Max(), Is.GreaterThanOrEqualTo(bestSteady + ReactionEdge));
            Assert.That(wins.Min(), Is.GreaterThanOrEqualTo(ReactingWinsOnHard));
        }

        [Test]
        public void BestReactingPlan_FinishesWithMoreMarginThanBestSteadyPlanOnHard()
        {
            var steady = RunWide(HardSteady, Difficulty.Hard, null, SafePromise, LongRunSeeds);
            var reacting = RunWide(HardReacting, Difficulty.Hard, null, SafePromise, LongRunSeeds);
            var blind = RunWide(HardReactingWithoutReaction, Difficulty.Hard, null, SafePromise, LongRunSeeds);

            Assert.That(reacting.Average(state => state.ElectionResult), Is.GreaterThanOrEqualTo(steady.Average(state => state.ElectionResult) + ReactingMargin));
            Assert.That(Count(blind, GameOutcome.Reelected) * ReactionShareOfWins, Is.LessThanOrEqualTo(Count(reacting, GameOutcome.Reelected)));
        }

        [Test]
        public void SpendingTheDebtAllowanceBeforeTheVote_AddsLittleOnHard()
        {
            var plain = RunWide(DebtTailScheduleWithoutTail, Difficulty.Hard, null, SciencePromise, LongRunSeeds);
            var tail = RunWide(DebtTailSchedule, Difficulty.Hard, null, SciencePromise, LongRunSeeds);

            Assert.That(Count(tail, GameOutcome.Reelected) - Count(plain, GameOutcome.Reelected), Is.LessThanOrEqualTo(TailEdge * plain.Count / Hundred));
        }

        [Test]
        public void ElectionYearGifts_DoNotBeatReactingOnHard()
        {
            var reacting = WinsPerHundred(RunWide(GoodBudgetFollowingMarket, Difficulty.Hard, null, SafePromise));
            foreach (var gift in new Action<GameState, TermSimulator>[] { FinalBurst, LongBurst, TaxGift, ModestTaxGift, YearLongTaxGift, SpendingGift, SocialYearShift })
            {
                var wins = WinsPerHundred(RunWide(gift, Difficulty.Hard, null, SafePromise));
                Assert.That(wins, Is.LessThanOrEqualTo(GiftWinsOnHard), gift.Method.Name);
                Assert.That(reacting, Is.GreaterThanOrEqualTo(wins + GiftGap), gift.Method.Name);
            }
        }

        [Test]
        public void ElectionYearGifts_AddLittleToASimpleBudgetOnHard()
        {
            var plain = WinsPerHundred(RunWide(EngagedPlus, Difficulty.Hard, null, SafePromise));
            foreach (var gift in new Action<GameState, TermSimulator>[] { FinalBurst, LongBurst, TaxGift, ModestTaxGift, YearLongTaxGift, SpendingGift, SocialYearShift })
                Assert.That(WinsPerHundred(RunWide(gift, Difficulty.Hard, null, SafePromise)) - plain, Is.LessThanOrEqualTo(SimpleGiftEdge), gift.Method.Name);
        }

        [Test]
        public void ElectionYearGifts_AddLittleToAGoodBudgetOnHard()
        {
            var plain = WinsPerHundred(RunWide(GoodBudget, Difficulty.Hard, null, SafePromise));
            foreach (var (name, gift) in GoodBudgetGifts)
                Assert.That(WinsPerHundred(RunWide(gift, Difficulty.Hard, null, SafePromise)) - plain, Is.LessThanOrEqualTo(GiftEdge), name);
        }

        [Test]
        public void Groups_TakeSidesUnderOrdinaryPolicy()
        {
            var months = 0;
            var moods = 0;
            var games = RunWide((state, sim) =>
            {
                EngagedPlus(state, sim);
                months++;
                if (state.Groups.Any(group => group.Mood != GroupMood.Neutral))
                    moods++;
            }, Difficulty.Hard, null, SafePromise);

            Assert.That(moods * MoodMonthsShare, Is.GreaterThanOrEqualTo(months));
            Assert.That(games.Sum(GroupEvents) * Hundred, Is.GreaterThanOrEqualTo(GroupEventsPerHundredGames * games.Count));
        }

        [Test]
        public void TaxHolidayBeforeElection_IsNotReliableOnHard()
        {
            var reacting = WinsPerHundred(RunWide(GoodBudgetFollowingMarket, Difficulty.Hard, null, SafePromise));
            var shortHoliday = WinsPerHundred(RunWide(TaxHoliday, Difficulty.Hard, null, SafePromise));
            var longHoliday = WinsPerHundred(RunWide(LongTaxHoliday, Difficulty.Hard, null, SafePromise));

            Assert.That(shortHoliday, Is.LessThanOrEqualTo(HolidayWinsOnHard));
            Assert.That(longHoliday, Is.LessThanOrEqualTo(HolidayWinsOnHard));
            Assert.That(reacting, Is.GreaterThanOrEqualTo(Math.Max(shortHoliday, longHoliday) + HolidayGap));
        }

        [Test]
        public void ReactingBudget_OnNormal_WinsMostGames()
        {
            Assert.That(WinsPerHundred(RunWide(GoodBudgetFollowingMarket, Difficulty.Normal, null, SafePromise)), Is.GreaterThanOrEqualTo(ReactingWinsOnNormal));
        }

        [Test]
        public void SimpleBudget_OnHard_MostlyLoses()
        {
            Assert.That(Count(Run(Engaged, Difficulty.Hard), GameOutcome.Reelected), Is.LessThanOrEqualTo(Seeds / 4));
        }

        [Test]
        public void ActionSpam_WithoutPolicy_Loses()
        {
            var results = Run(ActionSpam);

            Assert.That(_laws.Length, Is.EqualTo(LawCount));
            Assert.That(results.Average(state => state.EnactedLawIds.Count), Is.GreaterThan(1d));
            Assert.That(Seeds - Count(results, GameOutcome.Reelected), Is.GreaterThanOrEqualTo(SpamLosses));
        }

        [Test]
        public void SimpleBudgetWithLaws_OnHard_MostlyLoses()
        {
            var results = Run(EngagedPlus, Difficulty.Hard);

            Assert.That(results.Average(state => state.EnactedLawIds.Count), Is.GreaterThan(1d));
            Assert.That(Count(results, GameOutcome.Reelected), Is.LessThanOrEqualTo(Seeds / 4));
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
        [Timeout(ReportTimeoutMilliseconds)]
        public void Report()
        {
            var strategies = new (string Name, Action<GameState, TermSimulator> Play)[]
            {
                ("Passive", Passive), ("Engaged", Engaged), ("Populist", Populist), ("Austerity", Austerity),
                ("PressureSpam", PressureSpam), ("LateSplurge", LateSplurge), ("GrowthOnly", GrowthOnly), ("NoDefense", NoDefense),
                ("ActionSpam", ActionSpam), ("EngagedPlus", EngagedPlus), ("TechAndTrade", TechAndTrade), ("HoardSplurge", HoardThenSplurge)
            };
            var text = new StringBuilder("BALANCE strategy | win lost bankrupt ousted | approval | treasury | gdp | months\n");
            foreach (var difficulty in new[] { Difficulty.Easy, Difficulty.Hard })
            {
                var results = Run(Engaged, difficulty);
                var passive = Run(Passive, difficulty);
                text.AppendLine($"BALANCE {difficulty,-12} | engaged wins {Count(results, GameOutcome.Reelected)} approval {results.Average(s => s.Approval):0.0} | passive wins {Count(passive, GameOutcome.Reelected)} approval {passive.Average(s => s.Approval):0.0}");
            }

            var plusHard = Run(EngagedPlus, Difficulty.Hard);
            text.AppendLine($"BALANCE EngagedPlus Hard | wins {Count(plusHard, GameOutcome.Reelected)} of {Seeds} approval {plusHard.Average(s => s.Approval):0.0} laws {plusHard.Average(s => s.EnactedLawIds.Count):0.0}");
            foreach (var (name, play) in new (string, Action<GameState, TermSimulator>)[] { ("TechAndTrade", TechAndTrade), ("HoardSplurge", HoardThenSplurge) })
            {
                var hard = Run(play, Difficulty.Hard);
                text.AppendLine($"BALANCE {name} Hard | wins {Count(hard, GameOutcome.Reelected)} of {Seeds} approval {hard.Average(s => s.Approval):0.0}");
            }

            foreach (var difficulty in new[] { Difficulty.Normal, Difficulty.Hard })
            {
                var adaptive = Run(GoodBudgetFollowingMarket, difficulty, null, null, SafePromise);
                text.AppendLine($"BALANCE Reacting {difficulty} | wins {Count(adaptive, GameOutcome.Reelected)} of {Seeds} approval {adaptive.Average(s => s.Approval):0.0} vote {adaptive.Average(s => s.ElectionResult):0.0} treasury {adaptive.Average(s => s.Treasury):0.0}");
            }

            var resolver = new TurnResolver(_config, _techs, _promises, _laws, _groups);
            foreach (var (name, results) in new[] { ("Reacting", Run(GoodBudgetFollowingMarket, Difficulty.Hard, null, null, SafePromise)), ("EngagedPlus", Run(EngagedPlus, Difficulty.Hard)), ("TaxHoliday12", Run(TaxHoliday, Difficulty.Hard, null, null, SafePromise)), ("TaxHoliday24", Run(LongTaxHoliday, Difficulty.Hard, null, null, SafePromise)) })
            {
                var line = new StringBuilder($"BALANCE detail {name} Hard | vote {results.Average(s => s.ElectionResult):0.0} promise {results.Average(s => s.PromiseEffect):0.0} techs {results.Average(s => s.ResearchedTechIds.Count):0.0} laws {results.Average(s => s.EnactedLawIds.Count):0.0} gdp {results.Average(s => s.Gdp):0} treasury {results.Average(s => s.Treasury):0} infl {results.Average(s => s.Inflation) * 100:0.0} unemp {results.Average(s => s.Unemployment) * 100:0.0} avgApproval {results.Average(s => ElectionRules.TermAverage(s)):0.0} |");
                foreach (ApprovalFactorKind kind in Enum.GetValues(typeof(ApprovalFactorKind)))
                    line.Append($" {kind} {results.Average(s => resolver.ApprovalBreakdown(s).First(f => f.Kind == kind).Value):0.0}");
                text.AppendLine(line.ToString());
            }

            foreach (var difficulty in new[] { Difficulty.Easy, Difficulty.Normal, Difficulty.Hard })
            {
                var rows = new (string Name, List<GameState> Games)[]
                {
                    ("GoodBudget", RunWide(GoodBudget, difficulty, null, SafePromise)),
                    ("GoodBudgetFollowingMarket", RunWide(GoodBudgetFollowingMarket, difficulty, null, SafePromise)),
                    ("EngagedPlusSafe", RunWide(EngagedPlus, difficulty, null, SafePromise)),
                    ("EngagedPlus", RunWide(EngagedPlus, difficulty)),
                    ("Engaged", RunWide(Engaged, difficulty)),
                    ("TechAndTrade", RunWide(TechAndTrade, difficulty)),
                    ("HoardSplurge", RunWide(HoardThenSplurge, difficulty)),
                    ("TunedPlan", RunWide(TunedPlan, difficulty, null, SciencePromise)),
                    ("TunedPlanNoTail", RunWide(TunedPlanNoTail, difficulty, null, SciencePromise)),
                    ("TunedPlanWatchingMarket", RunWide(TunedPlanWatchingMarket, difficulty, null, SciencePromise)),
                    ("SmallState", RunWide(SmallState, difficulty, null, SafePromise)),
                    ("SmallStateWatchingMarket", RunWide(SmallStateWatchingMarket, difficulty, null, SafePromise)),
                    ("SocialYearShift", RunWide(SocialYearShift, difficulty, null, SafePromise)),
                    ("SocialBudget", RunWide(SocialBudget, difficulty, null, SafePromise)),
                    ("EngagedPlusWatchingMarket", RunWide(EngagedPlusWatchingMarket, difficulty, null, SafePromise)),
                    ("TunedPlanNoTailWatchingMarket", RunWide(TunedPlanNoTailWatchingMarket, difficulty, null, SciencePromise)),
                    ("YearPlan", RunWide(YearPlan, difficulty)),
                    ("YearPlanSafe", RunWide(YearPlan, difficulty, null, SafePromise)),
                    ("FinalBurst", RunWide(FinalBurst, difficulty, null, SafePromise)),
                    ("LongBurst", RunWide(LongBurst, difficulty, null, SafePromise)),
                    ("TaxGift", RunWide(TaxGift, difficulty, null, SafePromise)),
                    ("ModestTaxGift", RunWide(ModestTaxGift, difficulty, null, SafePromise)),
                    ("YearLongTaxGift", RunWide(YearLongTaxGift, difficulty, null, SafePromise)),
                    ("SpendingGift", RunWide(SpendingGift, difficulty, null, SafePromise)),
                    ("TaxHoliday12", RunWide(TaxHoliday, difficulty, null, SafePromise)),
                    ("TaxHoliday24", RunWide(LongTaxHoliday, difficulty, null, SafePromise)),
                    ("Passive", RunWide(Passive, difficulty))
                };
                foreach (var (name, games) in rows.Concat(GoodBudgetGifts.Select(gift => ("GoodBudget + " + gift.Name, RunWide(gift.Play, difficulty, null, SafePromise)))))
                    text.AppendLine($"BALANCE wide {difficulty} {name} | per 100 {WinsPerHundred(games):0} wins {Count(games, GameOutcome.Reelected)} of {games.Count} ousted {Count(games, GameOutcome.Ousted)} approval {games.Average(s => s.Approval):0.0} vote {games.Where(s => s.Month >= _config.TermLengthMonths).Select(s => s.ElectionResult).DefaultIfEmpty(0f).Average():0.0} promise {games.Average(s => s.PromiseEffect):0.0} treasury {games.Average(s => s.Treasury / s.Gdp) * 100:0}%");
            }

            foreach (var (name, play) in new (string, Action<GameState, TermSimulator>)[] { ("EngagedPlus", EngagedPlus), ("Reacting", GoodBudgetFollowingMarket), ("Populist", Populist), ("Austerity", Austerity) })
            {
                var months = 0;
                var any = 0;
                var support = 0;
                var discontent = 0;
                var upset = new Dictionary<string, int>();
                var games = RunWide((state, sim) =>
                {
                    play(state, sim);
                    months++;
                    foreach (var group in state.Groups.Where(group => group.Mood == GroupMood.Discontent))
                        upset[group.GroupId] = upset.TryGetValue(group.GroupId, out var count) ? count + 1 : 1;
                    if (state.Groups.Any(group => group.Mood != GroupMood.Neutral))
                        any++;
                    if (state.Groups.Any(group => group.Mood == GroupMood.Support))
                        support++;
                    if (state.Groups.Any(group => group.Mood == GroupMood.Discontent))
                        discontent++;
                }, Difficulty.Hard, null, SafePromise);
                text.AppendLine($"BALANCE moods {name} Hard | months {months} any {any} support {support} discontent {discontent} group events {games.Sum(GroupEvents)} upset {string.Join(" ", upset.OrderByDescending(pair => pair.Value).Select(pair => pair.Key + " " + pair.Value))} widest offset {games.Average(game => game.Groups.Max(group => Mathf.Abs(group.Offset))):0.0}");
            }

            foreach (var difficulty in new[] { Difficulty.Normal, Difficulty.Hard })
            {
                var plans = new (string Name, Action<GameState, TermSimulator> Play, Func<List<PromiseDefinition>, PromiseDefinition> Promise)[]
                {
                    ("good", GoodBudget, SafePromise), ("good + market", GoodBudgetFollowingMarket, SafePromise), ("good + unemployment", GoodBudgetRelievingUnemployment, SafePromise),
                    ("small", SmallState, SafePromise), ("small + market", SmallStateWatchingMarket, SafePromise),
                    ("simple", EngagedPlus, SafePromise), ("simple + market", EngagedPlusWatchingMarket, SafePromise),
                    ("best steady schedule", BestSteady, SafePromise), ("best steady schedule + market", BestSteadyFollowingMarket, SafePromise),
                    ("best steady schedule + rule of best reacting", BestSteadyReactingLikeBestPlan, SafePromise),
                    ("best reacting schedule", BestReacting, ArmyPromise), ("best reacting schedule without reaction", BestReactingWithoutReaction, ArmyPromise),
                    ("hard steady", HardSteady, SafePromise), ("hard steady + market", (state, sim) => { HardSteady(state, sim); FollowMarket(state, sim); }, SafePromise),
                    ("hard reacting", HardReacting, SafePromise), ("hard reacting without reaction", HardReactingWithoutReaction, SafePromise),
                    ("harder steady", HarderSteady, FriendsPromise), ("harder reacting", HarderReacting, ArmyPromise), ("harder reacting without reaction", HarderReactingWithoutReaction, ArmyPromise),
                    ("debt tail schedule", DebtTailSchedule, SciencePromise), ("debt tail schedule + market", (state, sim) => { DebtTailSchedule(state, sim); FollowMarket(state, sim); }, SciencePromise),
                    ("debt tail schedule without tail", DebtTailScheduleWithoutTail, SciencePromise), ("debt tail schedule without tail + market", DebtTailScheduleWithoutTailFollowingMarket, SciencePromise)
                };
                foreach (var (name, play, promise) in plans)
                {
                    var line = new StringBuilder($"BALANCE reaction {difficulty} {name} |");
                    var all = new List<GameState>();
                    for (var first = 1; first <= LongRunSeeds - Seeds + 1; first += Seeds)
                    {
                        var games = RunWide(play, difficulty, null, promise, Seeds, first);
                        all.AddRange(games);
                        line.Append($" {WinsPerHundred(games):0}");
                    }

                    text.AppendLine(line.Append($" | per 100 {WinsPerHundred(all):0.0} of {all.Count} games vote {all.Average(s => s.ElectionResult):0.00}").ToString());
                }
            }

            var spam = Run(ActionSpam);
            text.AppendLine($"BALANCE ActionSpam Normal | losses {Seeds - Count(spam, GameOutcome.Reelected)} of {Seeds} approval {spam.Average(s => s.Approval):0.0} laws {spam.Average(s => s.EnactedLawIds.Count):0.0}");

            foreach (var country in _map.PlayableCountries())
            {
                var engaged = Run(Engaged, Difficulty.Normal, country);
                var passive = Run(Passive, Difficulty.Normal, country);
                var reacting = Run(GoodBudgetFollowingMarket, Difficulty.Hard, country, null, SafePromise);
                text.AppendLine($"BALANCE {country.Id,-12} | engaged wins {Count(engaged, GameOutcome.Reelected)} approval {engaged.Average(s => s.Approval):0.0} | passive wins {Count(passive, GameOutcome.Reelected)} approval {passive.Average(s => s.Approval):0.0} | reacting hard wins {Count(reacting, GameOutcome.Reelected)} vote {reacting.Average(s => s.ElectionResult):0.0}");
            }

            foreach (var (name, play) in strategies)
            {
                var results = Run(play);
                text.AppendLine($"BALANCE {name,-12} | {Count(results, GameOutcome.Reelected),2} {Count(results, GameOutcome.LostElection),2} {Count(results, GameOutcome.Bankrupt),2} {Count(results, GameOutcome.Ousted),2} | {results.Average(s => s.Approval):0.0} vote {results.Average(s => s.ElectionResult):0.0} | {results.Average(s => s.Treasury):0.0} | {results.Average(s => s.Gdp):0.0} | {results.Average(s => s.Month):0.0}");
            }

            Debug.Log(text.ToString());
        }

        private List<GameState> Run(Action<GameState, TermSimulator> play, Difficulty difficulty = Difficulty.Normal, CountryDefinition country = null, Func<GameState, EventDefinition, int> choose = null, Func<List<PromiseDefinition>, PromiseDefinition> promise = null, int seeds = Seeds, int firstSeed = 1)
        {
            var results = new List<GameState>();
            for (var seed = firstSeed; seed < firstSeed + seeds; seed++)
            {
                var state = NewGameFactory.Create(country != null ? country : _map.FindCountry("KAZ"), _map.Countries, _config, seed, difficulty, _groups);
                results.Add(new TermSimulator(_config, _techs, _events, _promises, id => _map.FindCountry(id).Temperament, _laws, _groups).Run(state, play, choose ?? BestChoice, promise));
            }

            return results;
        }

        private static int Count(List<GameState> results, GameOutcome outcome) => results.Count(state => state.Outcome == outcome);

        private static double WinsPerHundred(List<GameState> results) => (double)Hundred * Count(results, GameOutcome.Reelected) / results.Count;

        private int BestChoice(GameState state, EventDefinition definition) => BestChoice(state, definition, _config);

        internal static int BestChoice(GameState state, EventDefinition definition, BalanceConfig config)
        {
            var best = 0;
            for (var i = 1; i < definition.Choices.Count; i++)
            {
                if (Score(state, definition.Choices[i], config) > Score(state, definition.Choices[best], config))
                    best = i;
            }

            return best;
        }

        private static double Score(GameState state, EventChoice choice, BalanceConfig config)
        {
            var effect = EventRules.Outcome(state, choice, config);
            var treasury = effect.TreasuryBillions * config.ReferenceGdpBillions / state.Gdp;
            return effect.Approval + treasury * 0.5 + effect.GdpPercent * 3 + effect.Relation * 0.1 + effect.Army * 0.2;
        }

        private int GroupEvents(GameState state)
        {
            return state.EventLog.Count(entry => EventRules.Find(_events, entry.EventId)?.Trigger is EventTrigger.GroupDiscontent or EventTrigger.GroupSupport);
        }

        private List<GameState> RunWide(Action<GameState, TermSimulator> play, Difficulty difficulty, Func<GameState, EventDefinition, int> choose = null, Func<List<PromiseDefinition>, PromiseDefinition> promise = null, int seeds = Seeds, int firstSeed = 1)
        {
            return _map.PlayableCountries().SelectMany(country => Run(play, difficulty, country, choose, promise, seeds, firstSeed)).ToList();
        }

        internal static PromiseDefinition SafePromise(List<PromiseDefinition> offers)
        {
            return offers.OrderBy(offer => offer.Kind switch
            {
                PromiseKind.TreatyCount => 0,
                PromiseKind.TechCount => 1,
                PromiseKind.GdpGrowth => 2,
                PromiseKind.Friends => 3,
                _ => 4
            }).First();
        }

        private static void GoodBudget(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Apply(state, (GoodTax, GoodSpending, GoodEconomyWeight, 1f, GoodDefenseWeight));
        }

        private static void GoodBudgetFollowingMarket(GameState state, TermSimulator sim)
        {
            GoodBudget(state, sim);
            FollowMarket(state, sim);
        }

        private static void GoodBudgetRelievingUnemployment(GameState state, TermSimulator sim)
        {
            GoodBudget(state, sim);
            RelieveUnemployment(state, sim);
        }

        private static readonly (string Name, Action<GameState, TermSimulator> Play)[] GoodBudgetGifts =
        {
            ("burst 3 months", (state, sim) => { GoodBudget(state, sim); Burst(state, sim, BurstMonths); }),
            ("burst 6 months", (state, sim) => { GoodBudget(state, sim); Burst(state, sim, BurstMonths * 2); }),
            ("deep tax cut 6 months", (state, sim) => { GoodBudget(state, sim); CutTaxes(state, sim, GiftMonths, DeepTaxCut); }),
            ("mild tax cut 12 months", (state, sim) => { GoodBudget(state, sim); CutTaxes(state, sim, GiftMonths * 2, MildTaxCut); }),
            ("social spending 6 months", (state, sim) => { GoodBudget(state, sim); RaiseSocialSpending(state, sim, GiftMonths); }),
            ("tax cut and social weights 12 months", (state, sim) => { GoodBudget(state, sim); CutTaxes(state, sim, GiftMonths * 2, MildTaxCut); TiltToSocial(state, sim, GiftMonths * 2); })
        };

        private static void CutTaxes(GameState state, TermSimulator sim, int months, float cut)
        {
            if (IsElectionEve(state, sim, months))
                state.Policy.TaxRate -= cut;
        }

        private static void RaiseSocialSpending(GameState state, TermSimulator sim, int months)
        {
            if (!IsElectionEve(state, sim, months))
                return;

            state.Policy.SpendingRate += GiftSpendingRise;
            TiltToSocial(state, sim, months);
        }

        private static void TiltToSocial(GameState state, TermSimulator sim, int months)
        {
            if (!IsElectionEve(state, sim, months))
                return;

            state.Policy.EconomyWeight = GiftOtherWeight;
            state.Policy.SocialWeight = 1f;
            state.Policy.DefenseWeight = GiftOtherWeight;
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
                    TechRules.TrySelect(state, next, sim.Config);
            }

            foreach (var relation in state.Relations)
            {
                if (sim.Do(state, relation, DiplomaticAction.Trade))
                    continue;
                if (!relation.HasTrade && state.Treasury > state.Gdp * 0.04)
                    sim.Do(state, relation, DiplomaticAction.Aid);
            }
        }

        private static void ActionSpam(GameState state, TermSimulator sim)
        {
            foreach (var law in sim.Laws)
            {
                if (LawRules.TryEnact(state, law, sim.Config))
                    break;
            }

            if (!sim.Army.TryOrder(state, ArmyOrder.Rearm))
                sim.Army.TryOrder(state, ArmyOrder.Drills);

            if (!sim.Intel.TryCounter(state) && !sim.Intel.TryForecast(state, sim.Events) && state.Relations.Count > 0)
                sim.Intel.TryInfluence(state, state.Relations[state.Month % state.Relations.Count], string.Empty);

            sim.Loans.TryTake(state);
        }

        internal static void EngagedPlus(GameState state, TermSimulator sim)
        {
            Engaged(state, sim);

            var reserve = state.Gdp * SafeReserveShare;
            foreach (var law in sim.Laws)
            {
                var helps = law.GrowthBonus > 0f || law.ApprovalBonus > 0f || law.ResearchBonus > 0f;
                if (helps && state.Treasury - LawRules.Cost(state, law) > reserve && LawRules.TryEnact(state, law, sim.Config))
                    break;
            }

            if (state.Treasury < 0d)
                sim.Loans.TryTake(state);

            if (state.Treasury <= reserve)
                return;

            if (sim.Intel.TryForecast(state, sim.Events))
                return;

            var upcoming = EventRules.Find(sim.Events, state.ForecastEventId);
            if (upcoming == null || !sim.Intel.HasForecast(state) || !upcoming.Choices.Any(choice => choice.NeedsArmy && !EventRules.Passes(state, choice, sim.Config)))
                return;

            if (!sim.Army.TryOrder(state, ArmyOrder.Rearm))
                sim.Army.TryOrder(state, ArmyOrder.Drills);
            sim.Intel.TryCounter(state);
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

        private static void TechAndTrade(GameState state, TermSimulator sim)
        {
            state.Policy.EconomyWeight = 1f;
            state.Policy.SocialWeight = 1f;
            state.Policy.DefenseWeight = 0.3f;
            ResearchEconomyFirst(state, sim);
            SignTrade(state, sim);
        }

        private static void HoardThenSplurge(GameState state, TermSimulator sim)
        {
            TechAndTrade(state, sim);
            var hoarding = state.Month < HoardMonths;
            state.Policy.TaxRate = hoarding ? 0.3f : 0.06f;
            state.Policy.SpendingRate = hoarding ? 0.15f : 0.25f;
        }

        private static PromiseDefinition SciencePromise(List<PromiseDefinition> offers)
        {
            return offers.OrderBy(offer => offer.Kind switch
            {
                PromiseKind.TechCount => 0,
                PromiseKind.TreatyCount => 1,
                PromiseKind.GdpGrowth => 2,
                PromiseKind.Friends => 3,
                _ => 4
            }).First();
        }

        private static void TunedPlan(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Apply(state, TunedPlans[state.Month >= TunedTailMonth ? TunedPlans.Length - 1 : Math.Min(state.Month / TunedSegmentMonths, TunedPlans.Length - 2)]);
            if (state.Month == TunedLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static PromiseDefinition ArmyPromise(List<PromiseDefinition> offers)
        {
            return offers.OrderBy(offer => offer.Kind switch
            {
                PromiseKind.Army => 0,
                PromiseKind.TreatyCount => 1,
                PromiseKind.TechCount => 2,
                PromiseKind.GdpGrowth => 3,
                PromiseKind.Friends => 4,
                _ => 5
            }).First();
        }

        private static void EngagedWithLaws(GameState state, TermSimulator sim)
        {
            Engaged(state, sim);

            var reserve = state.Gdp * SafeReserveShare;
            foreach (var law in sim.Laws)
            {
                var helps = law.GrowthBonus > 0f || law.ApprovalBonus > 0f || law.ResearchBonus > 0f;
                if (helps && state.Treasury - LawRules.Cost(state, law) > reserve && LawRules.TryEnact(state, law, sim.Config))
                    break;
            }
        }

        private static void Follow(GameState state, (int FromMonth, float Tax, float Spending, float Economy, float Social, float Defense)[] schedule)
        {
            var plan = schedule[0];
            foreach (var step in schedule)
            {
                if (state.Month >= step.FromMonth)
                    plan = step;
            }

            Apply(state, (plan.Tax, plan.Spending, plan.Economy, plan.Social, plan.Defense));
        }

        private static PromiseDefinition FriendsPromise(List<PromiseDefinition> offers)
        {
            return offers.OrderBy(offer => offer.Kind switch
            {
                PromiseKind.Friends => 0,
                PromiseKind.TreatyCount => 1,
                PromiseKind.TechCount => 2,
                PromiseKind.GdpGrowth => 3,
                PromiseKind.Reserve => 4,
                _ => 5
            }).First();
        }

        private static void FollowSegments(GameState state, (float Tax, float Spending, float Economy, float Social, float Defense)[] segments, int tailMonth)
        {
            Apply(state, segments[state.Month >= tailMonth ? segments.Length - 1 : Math.Min(state.Month / TunedSegmentMonths, segments.Length - 2)]);
        }

        private static void ShiftWithMarket(GameState state, TermSimulator sim, (float Tax, float Spending, float Economy, float Social, float Defense) slump, (float Tax, float Spending, float Economy, float Social, float Defense) boom)
        {
            var threshold = sim.Config.MarketPhaseThreshold;
            if (Mathf.Abs(state.MarketIndex) <= threshold)
                return;

            var shift = state.MarketIndex < 0f ? slump : boom;
            var policy = state.Policy;
            policy.TaxRate += shift.Tax;
            policy.SpendingRate += shift.Spending;
            policy.EconomyWeight = Mathf.Clamp01(policy.EconomyWeight + shift.Economy);
            policy.SocialWeight = Mathf.Clamp01(policy.SocialWeight + shift.Social);
            policy.DefenseWeight = Mathf.Clamp01(policy.DefenseWeight + shift.Defense);
        }

        private static void HardSteady(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            FollowSegments(state, HardSteadySegments, HardSteadyTailMonth);
            if (state.Month == HardSteadyLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void HardReactingWithoutReaction(GameState state, TermSimulator sim)
        {
            EngagedWithLaws(state, sim);
            FollowSegments(state, HardReactingSegments, HardReactingTailMonth);
            if (state.Month == HardReactingLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void HardReacting(GameState state, TermSimulator sim)
        {
            HardReactingWithoutReaction(state, sim);
            ShiftWithMarket(state, sim, HardReactingSlump, HardReactingBoom);
        }

        private static void HarderSteady(GameState state, TermSimulator sim)
        {
            EngagedWithLaws(state, sim);
            FollowSegments(state, HarderSteadySegments, HarderSteadyTailMonth);
            if (state.Month == HarderSteadyLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void HarderReactingWithoutReaction(GameState state, TermSimulator sim)
        {
            EngagedWithLaws(state, sim);
            FollowSegments(state, HarderReactingSegments, HarderReactingTailMonth);
            if (state.Month == HarderReactingLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void HarderReacting(GameState state, TermSimulator sim)
        {
            HarderReactingWithoutReaction(state, sim);
            ShiftWithMarket(state, sim, HarderReactingSlump, HarderReactingBoom);
        }

        private static void BestSteady(GameState state, TermSimulator sim)
        {
            EngagedWithLaws(state, sim);
            Follow(state, BestSteadySchedule);
            if (state.Month == BestSteadyLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void BestReactingWithoutReaction(GameState state, TermSimulator sim)
        {
            EngagedWithLaws(state, sim);
            Follow(state, BestReactingSchedule);
            if (state.Month == BestReactingLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void BestReacting(GameState state, TermSimulator sim)
        {
            BestReactingWithoutReaction(state, sim);
            ReactLikeBestPlan(state, sim);
        }

        private static void BestSteadyFollowingMarket(GameState state, TermSimulator sim)
        {
            BestSteady(state, sim);
            FollowMarket(state, sim);
        }

        private static void BestSteadyReactingLikeBestPlan(GameState state, TermSimulator sim)
        {
            BestSteady(state, sim);
            ReactLikeBestPlan(state, sim);
        }

        private static void ReactLikeBestPlan(GameState state, TermSimulator sim)
        {
            var policy = state.Policy;
            if (state.MarketIndex < -sim.Config.MarketPhaseThreshold)
            {
                policy.TaxRate -= 0.05f;
                policy.SpendingRate += 0.02f;
                policy.EconomyWeight = Mathf.Clamp01(policy.EconomyWeight - 0.2f);
                policy.SocialWeight = Mathf.Clamp01(policy.SocialWeight + 0.2f);
            }
            else if (state.MarketIndex > sim.Config.MarketPhaseThreshold)
            {
                policy.SpendingRate -= 0.01f;
                policy.EconomyWeight = Mathf.Clamp01(policy.EconomyWeight - 0.4f);
                policy.SocialWeight = Mathf.Clamp01(policy.SocialWeight + 0.6f);
                policy.DefenseWeight = Mathf.Clamp01(policy.DefenseWeight + 0.2f);
            }
        }

        private static void DebtTailSchedule(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Apply(state, DebtTailPlans[Math.Min(state.Month / TunedSegmentMonths, DebtTailPlans.Length - 1)]);
            if (state.Month == DebtTailLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void DebtTailScheduleWithoutTailFollowingMarket(GameState state, TermSimulator sim)
        {
            DebtTailScheduleWithoutTail(state, sim);
            FollowMarket(state, sim);
        }

        private static void DebtTailScheduleWithoutTail(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Apply(state, DebtTailPlans[Math.Min(state.Month / TunedSegmentMonths, DebtTailPlans.Length - 2)]);
            if (state.Month == DebtTailLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void TunedPlanNoTail(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Apply(state, TunedPlans[Math.Min(state.Month / TunedSegmentMonths, TunedPlans.Length - 3)]);
            if (state.Month == TunedLoanMonth)
                sim.Loans.TryTake(state);
        }

        private static void SocialYearShift(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            if (IsElectionEve(state, sim, GiftMonths * 2))
                Apply(state, (ModestGiftTax, state.Policy.SpendingRate, GiftSideWeight, 1f, GiftSideWeight));
        }

        private static void SocialBudget(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Apply(state, (ModestGiftTax, state.Policy.SpendingRate, GiftSideWeight, 1f, GiftSideWeight));
        }

        private static void EngagedPlusWatchingMarket(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            FollowMarket(state, sim);
        }

        private static void TunedPlanNoTailWatchingMarket(GameState state, TermSimulator sim)
        {
            TunedPlanNoTail(state, sim);
            FollowMarket(state, sim);
        }

        private static void TunedPlanWatchingMarket(GameState state, TermSimulator sim)
        {
            TunedPlan(state, sim);
            FollowMarket(state, sim);
        }

        private static void SmallState(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Apply(state, (SmallStateRate, SmallStateRate, SmallStateSideWeight, 1f, SmallStateSideWeight));
        }

        private static void SmallStateWatchingMarket(GameState state, TermSimulator sim)
        {
            SmallState(state, sim);
            FollowMarket(state, sim);
        }

        private static void FollowMarket(GameState state, TermSimulator sim)
        {
            var config = sim.Config;
            if (state.MarketIndex < -config.MarketPhaseThreshold)
            {
                state.Policy.SpendingRate += SlumpSpendingRise;
                state.Policy.EconomyWeight = Mathf.Clamp01(state.Policy.EconomyWeight + CycleEconomyShift);
            }
            else if (state.MarketIndex > config.MarketPhaseThreshold)
            {
                state.Policy.SpendingRate -= BoomSpendingCut;
                state.Policy.EconomyWeight = Mathf.Clamp01(state.Policy.EconomyWeight - CycleEconomyShift);
            }
        }

        private static void RelieveUnemployment(GameState state, TermSimulator sim)
        {
            if (state.Unemployment > sim.Config.ToleratedUnemployment)
                state.Policy.SpendingRate += UnemploymentSpendingRise;
        }

        private static void Apply(GameState state, (float Tax, float Spending, float Economy, float Social, float Defense) plan)
        {
            state.Policy.TaxRate = plan.Tax;
            state.Policy.SpendingRate = plan.Spending;
            state.Policy.EconomyWeight = plan.Economy;
            state.Policy.SocialWeight = plan.Social;
            state.Policy.DefenseWeight = plan.Defense;
        }

        private static void YearPlan(GameState state, TermSimulator sim)
        {
            var plan = YearPlans[Math.Min(state.Month / 12, YearPlans.Length - 1)];
            state.Policy.TaxRate = plan.Tax;
            state.Policy.SpendingRate = plan.Spending;
            state.Policy.EconomyWeight = plan.Economy;
            state.Policy.SocialWeight = plan.Social;
            state.Policy.DefenseWeight = plan.Defense;
            ResearchEconomyFirst(state, sim);
            SignTrade(state, sim);
            var reserve = state.Gdp * SafeReserveShare;
            foreach (var law in sim.Laws)
            {
                var helps = law.GrowthBonus > 0f || law.ApprovalBonus > 0f || law.ResearchBonus > 0f;
                if (helps && state.Treasury - LawRules.Cost(state, law) > reserve && LawRules.TryEnact(state, law, sim.Config))
                    break;
            }
        }

        private static void FinalBurst(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Burst(state, sim, BurstMonths);
        }

        private static void LongBurst(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            Burst(state, sim, BurstMonths * 2);
        }

        private static void TaxGift(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            if (IsElectionEve(state, sim, GiftMonths))
                state.Policy.TaxRate = sim.Config.MinTaxRate;
        }

        private static void ModestTaxGift(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            if (IsElectionEve(state, sim, GiftMonths))
                state.Policy.TaxRate = ModestGiftTax;
        }

        private static void YearLongTaxGift(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            if (IsElectionEve(state, sim, GiftMonths * 2))
                state.Policy.TaxRate = YearGiftTax;
        }

        private static void SpendingGift(GameState state, TermSimulator sim)
        {
            EngagedPlus(state, sim);
            if (!IsElectionEve(state, sim, GiftMonths))
                return;

            state.Policy.SpendingRate = GiftSpending;
            state.Policy.EconomyWeight = GiftSideWeight;
            state.Policy.SocialWeight = 1f;
            state.Policy.DefenseWeight = GiftSideWeight;
        }

        private static bool IsElectionEve(GameState state, TermSimulator sim, int months) => state.Month >= sim.Config.TermLengthMonths - months;

        private static void Burst(GameState state, TermSimulator sim, int months)
        {
            if (!IsElectionEve(state, sim, months))
                return;

            state.Policy.TaxRate = sim.Config.MinTaxRate;
            state.Policy.SpendingRate = sim.Config.MaxSpendingRate;
            state.Policy.EconomyWeight = 0f;
            state.Policy.SocialWeight = 1f;
            state.Policy.DefenseWeight = 0f;
        }

        private static void TaxHoliday(GameState state, TermSimulator sim) => Holiday(state, sim, HolidayMonths);

        private static void LongTaxHoliday(GameState state, TermSimulator sim) => Holiday(state, sim, HolidayMonths * 2);

        private static void Holiday(GameState state, TermSimulator sim, int months)
        {
            var saving = state.Month < sim.Config.TermLengthMonths - months;
            state.Policy.TaxRate = saving ? 0.3f : 0.13f;
            state.Policy.SpendingRate = saving ? 0.21f : 0.2f;
            state.Policy.EconomyWeight = saving ? 1f : 0.3f;
            state.Policy.SocialWeight = saving ? 0.6f : 1f;
            state.Policy.DefenseWeight = 0.6f;
            ResearchEconomyFirst(state, sim);
            SignTrade(state, sim);
            foreach (var law in sim.Laws)
            {
                var helps = law.GrowthBonus > 0f || law.ApprovalBonus > 0f || law.ResearchBonus > 0f;
                if (helps && LawRules.TryEnact(state, law, sim.Config))
                    break;
            }
        }

        private static void ResearchEconomyFirst(GameState state, TermSimulator sim)
        {
            if (!string.IsNullOrEmpty(state.ActiveTechId))
                return;

            var next = sim.Techs.Where(tech => TechRules.IsAvailable(state, tech)).OrderBy(tech => tech.Branch == TechBranch.Economy ? 0 : 1).FirstOrDefault();
            if (next != null)
                TechRules.TrySelect(state, next, sim.Config);
        }

        private static void SignTrade(GameState state, TermSimulator sim)
        {
            foreach (var relation in state.Relations)
            {
                if (sim.Do(state, relation, DiplomaticAction.Trade))
                    continue;
                if (!relation.HasTrade && state.Treasury > state.Gdp * 0.04)
                    sim.Do(state, relation, DiplomaticAction.Aid);
            }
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
