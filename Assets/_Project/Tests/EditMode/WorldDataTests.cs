using System.Linq;
using NUnit.Framework;
using PresidentSimulator.Events;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class WorldDataTests
    {
        private const string MapPath = "Assets/_Project/Data/World/CentralAsiaMap.asset";
        private const string EventsFolder = "Assets/_Project/Data/Events";
        private const int MinNeighbors = 3;
        private const int MaxNeighbors = 6;
        private const int PlayableCount = 20;
        private const int Seed = 1;

        private MapDefinition _map;
        private BalanceConfig _config;

        [OneTimeSetUp]
        public void LoadMap()
        {
            _map = AssetDatabase.LoadAssetAtPath<MapDefinition>(MapPath);
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
        }

        [OneTimeTearDown]
        public void Release() => Object.DestroyImmediate(_config);

        [Test]
        public void Countries_HaveUniqueIdsAndKnownNeighbors()
        {
            var ids = _map.Countries.Select(country => country.Id).ToList();

            Assert.That(ids.Distinct().Count(), Is.EqualTo(ids.Count));
            foreach (var country in _map.PlayableCountries())
            {
                Assert.That(country.Neighbors.Count, Is.GreaterThanOrEqualTo(MinNeighbors), country.Id);
                foreach (var neighbor in country.Neighbors)
                    Assert.That(ids, Does.Contain(neighbor), country.Id + " → " + neighbor);
            }
        }

        [Test]
        public void SyncRelations_RestoresMissingNeighbors_AndKeepsExistingValues()
        {
            foreach (var country in _map.PlayableCountries())
            {
                var state = NewGameFactory.Create(country, _map.Countries, _config, Seed);
                var expected = state.Relations.Count;
                var kept = state.Relations[0];
                kept.Value = 77;
                state.Relations.RemoveAt(state.Relations.Count - 1);

                NewGameFactory.SyncRelations(state, country, _map.Countries);
                NewGameFactory.SyncRelations(state, country, _map.Countries);

                Assert.That(state.Relations.Count, Is.EqualTo(expected), country.Id);
                Assert.That(state.Relations[0].Value, Is.EqualTo(77), country.Id);
            }
        }

        [Test]
        public void Map_HasTwentyPlayableCountries()
        {
            Assert.That(_map.Countries.Count, Is.EqualTo(PlayableCount));
            Assert.That(_map.PlayableCountries().Count, Is.EqualTo(PlayableCount));
        }

        [Test]
        public void PlayableCountries_HaveFewEnoughNeighborsForDiplomacyPanel()
        {
            foreach (var country in _map.PlayableCountries())
                Assert.That(country.Neighbors.Count, Is.LessThanOrEqualTo(MaxNeighbors), country.Id);
        }

        [Test]
        public void PlayableNeighbors_ListEachOther()
        {
            foreach (var country in _map.PlayableCountries())
            {
                foreach (var id in country.Neighbors)
                {
                    var neighbor = _map.FindCountry(id);
                    if (neighbor.IsPlayable)
                        Assert.That(neighbor.Neighbors, Does.Contain(country.Id), id + " → " + country.Id);
                }
            }
        }

        [Test]
        public void Neighbors_AreHostileToEachOtherOnlyBothWays()
        {
            foreach (var country in _map.PlayableCountries())
            {
                foreach (var id in country.Neighbors)
                {
                    var neighbor = _map.FindCountry(id);
                    Assert.That(neighbor.RelationTo(country.Id) < 0, Is.EqualTo(country.RelationTo(id) < 0), country.Id + " ↔ " + id);
                }
            }
        }

        [Test]
        public void PlayableCountries_HaveStartingData()
        {
            foreach (var country in _map.PlayableCountries())
            {
                Assert.That(country.Flag, Is.Not.Null, country.Id);
                Assert.That(country.Portrait, Is.Not.Null, country.Id);
                Assert.That(country.LeaderName, Is.Not.Empty, country.Id);
                Assert.That(country.LeaderTitle, Is.Not.Empty, country.Id);
                Assert.That(country.StartGdpBillions, Is.GreaterThan(0d), country.Id);
                Assert.That(country.StartTreasuryBillions, Is.GreaterThan(0d), country.Id);
                Assert.That(country.Outline.Points.Length, Is.GreaterThan(MinNeighbors), country.Id);
            }
        }

        [Test]
        public void NewGame_UsesPairRelation_WhenNeighborHasOne()
        {
            foreach (var player in _map.PlayableCountries())
            {
                var state = NewGameFactory.Create(player, _map.Countries, _config, Seed);

                Assert.That(state.Relations.Select(relation => relation.CountryId), Is.EquivalentTo(player.Neighbors), player.Id);
                foreach (var relation in state.Relations)
                    Assert.That(relation.Value, Is.EqualTo(_map.FindCountry(relation.CountryId).RelationTo(player.Id)), player.Id + " ← " + relation.CountryId);
            }
        }

        [Test]
        public void EventsLimitedToPlayers_HaveRelationsWithEveryChoiceCountry()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:" + nameof(EventDefinition), new[] { EventsFolder }))
            {
                var definition = AssetDatabase.LoadAssetAtPath<EventDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (var playerId in definition.PlayerCountryIds)
                {
                    var player = _map.FindCountry(playerId);
                    Assert.That(player, Is.Not.Null, definition.Id + " → " + playerId);
                    foreach (var choice in definition.Choices.Where(choice => !string.IsNullOrEmpty(choice.RelationCountryId)))
                        Assert.That(player.Neighbors, Does.Contain(choice.RelationCountryId), definition.Id + ": " + playerId + " → " + choice.RelationCountryId);
                }
            }
        }

        [Test]
        public void CountryDefinition_FallsBackToInitialRelation()
        {
            var armenia = _map.FindCountry("ARM");
            var azerbaijan = _map.FindCountry("AZE");

            Assert.That(azerbaijan.RelationTo(armenia.Id), Is.LessThan(0));
            Assert.That(azerbaijan.RelationTo("KAZ"), Is.GreaterThan(azerbaijan.RelationTo(armenia.Id)));
        }
    }
}
