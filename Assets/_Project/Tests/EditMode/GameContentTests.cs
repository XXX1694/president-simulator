using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PresidentSimulator.Core;
using PresidentSimulator.Events;
using PresidentSimulator.Laws;
using PresidentSimulator.Promises;
using PresidentSimulator.Society;
using PresidentSimulator.Technology;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class GameContentTests
    {
        private const string DataRoot = "Assets/_Project/Data/";
        private const int ChainsPerBranch = 3;
        private static readonly float[] TierCosts = { 12f, 24f, 40f };

        private GameContent _content;

        [OneTimeSetUp]
        public void LoadContent()
        {
            _content = AssetDatabase.LoadAssetAtPath<GameContent>(DataRoot + "Content/GameContent.asset");
        }

        [Test]
        public void EveryTech_HasIcon()
        {
            foreach (var tech in _content.Techs)
                Assert.That(tech.Icon, Is.Not.Null, tech.Id);
        }

        [Test]
        public void EveryBranch_HasThreeChainsOfThreeTiers()
        {
            foreach (TechBranch branch in System.Enum.GetValues(typeof(TechBranch)))
            {
                var roots = _content.Techs.Where(tech => tech.Branch == branch && tech.Prerequisite == null).ToList();
                Assert.That(roots, Has.Count.EqualTo(ChainsPerBranch), branch.ToString());
                foreach (var root in roots)
                {
                    var tech = root;
                    foreach (var cost in TierCosts)
                    {
                        Assert.That(tech, Is.Not.Null, root.Id);
                        Assert.That(tech.Cost, Is.EqualTo(cost), tech.Id);
                        Assert.That(tech.Branch, Is.EqualTo(branch), tech.Id);
                        var current = tech;
                        tech = _content.Techs.SingleOrDefault(item => item.Prerequisite == current);
                    }

                    Assert.That(tech, Is.Null, root.Id);
                }
            }
        }

        [Test]
        public void Content_ListsEveryEvent()
        {
            Assert.That(_content.Events, Is.EquivalentTo(LoadAll<EventDefinition>("Events")));
        }

        [Test]
        public void Content_ListsEveryPromise()
        {
            Assert.That(_content.Promises, Is.EquivalentTo(LoadAll<PromiseDefinition>("Promises")));
        }

        [Test]
        public void Content_ListsEveryTechnology()
        {
            Assert.That(_content.Techs, Is.EquivalentTo(LoadAll<TechDefinition>("Technology")));
        }

        [Test]
        public void Content_ListsEveryLaw()
        {
            Assert.That(_content.Laws, Is.EquivalentTo(LoadAll<LawDefinition>("Laws")));
        }

        [Test]
        public void Content_ListsEverySocialGroup()
        {
            Assert.That(_content.Groups, Is.EquivalentTo(LoadAll<SocialGroupDefinition>("Society")));
        }

        [Test]
        public void SocialGroups_HaveUniqueIds_AndCoverTheElectorate()
        {
            Assert.That(_content.Groups.Select(group => group.Id).Distinct().Count(), Is.EqualTo(_content.Groups.Count));
            Assert.That(_content.Groups.Sum(group => group.Share), Is.EqualTo(1f).Within(1e-4f));
        }

        private static List<T> LoadAll<T>(string folder) where T : Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { DataRoot + folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .ToList();
        }
    }
}
