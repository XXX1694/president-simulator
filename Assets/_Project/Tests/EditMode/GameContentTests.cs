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
