using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Promises
{
    public static class PromiseRules
    {
        public const int OfferCount = 3;
        private const int SeedMultiplier = 15485863;
        private const int FriendRelation = 50;

        public static bool NeedsChoice(GameState state, IReadOnlyList<PromiseDefinition> deck)
        {
            return !state.IsOver && state.Month == 0 && string.IsNullOrEmpty(state.PromiseId) && deck != null && deck.Count > 0;
        }

        public static List<PromiseDefinition> Offer(GameState state, IReadOnlyList<PromiseDefinition> deck)
        {
            var pool = new List<PromiseDefinition>();
            foreach (var promise in deck)
            {
                if (promise != null)
                    pool.Add(promise);
            }

            var random = new System.Random(unchecked(state.Seed * SeedMultiplier));
            for (var i = pool.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            if (pool.Count > OfferCount)
                pool.RemoveRange(OfferCount, pool.Count - OfferCount);
            return pool;
        }

        public static PromiseDefinition Find(IReadOnlyList<PromiseDefinition> deck, string id)
        {
            if (deck == null || string.IsNullOrEmpty(id))
                return null;

            foreach (var promise in deck)
            {
                if (promise != null && promise.Id == id)
                    return promise;
            }

            return null;
        }

        public static float Value(GameState state, PromiseDefinition promise) => promise.Kind switch
        {
            PromiseKind.GdpGrowth => state.StartGdp <= 0d ? 0f : (float)(state.Gdp / state.StartGdp - 1d),
            PromiseKind.TechCount => state.ResearchedTechIds.Count,
            PromiseKind.TreatyCount => DiplomacyRules.TradeCount(state) + DiplomacyRules.SecurityCount(state),
            PromiseKind.Reserve => state.Gdp <= 0d ? 0f : (float)(state.Treasury / state.Gdp),
            PromiseKind.Army => state.Army,
            PromiseKind.Friends => state.Relations.FindAll(relation => relation.Value >= FriendRelation).Count,
            _ => 0f
        };

        public static float Progress(GameState state, PromiseDefinition promise)
        {
            return promise.Target <= 0f ? 1f : Mathf.Clamp01(Value(state, promise) / promise.Target);
        }

        public static bool IsKept(GameState state, PromiseDefinition promise) => Value(state, promise) >= promise.Target;

        public static float ElectionEffect(GameState state, PromiseDefinition promise)
        {
            if (promise == null)
                return 0f;

            return IsKept(state, promise) ? promise.Bonus : -promise.Penalty;
        }
    }
}
