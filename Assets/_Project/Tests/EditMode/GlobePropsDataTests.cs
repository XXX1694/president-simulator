using NUnit.Framework;
using PresidentSimulator.Globe;
using PresidentSimulator.World;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class GlobePropsDataTests
    {
        private const string MapPath = "Assets/_Project/Data/World/CentralAsiaMap.asset";
        private const string ConfigPath = "Assets/_Project/Data/Globe/GlobeProps.asset";
        private const string GlobePath = "Assets/_Project/Prefabs/Globe/Globe.prefab";
        private const float SampleDegrees = 0.1f;

        private MapDefinition _map;
        private GlobePropsConfig _config;

        [OneTimeSetUp]
        public void Load()
        {
            _map = AssetDatabase.LoadAssetAtPath<MapDefinition>(MapPath);
            _config = AssetDatabase.LoadAssetAtPath<GlobePropsConfig>(ConfigPath);
        }

        [Test]
        public void EveryCountry_GetsACity()
        {
            foreach (var country in _map.Countries)
            {
                var entry = _config.Find(country.Id);
                var economy = CityRules.Economy(entry != null ? entry.GdpBillions : 0f, country.StartGdpBillions, country.PopulationMillions, _config.BillionsPerMillion);
                Assert.That(economy, Is.GreaterThan(0d), country.Id);
                Assert.That(CityRules.Plan(economy, CityRules.Seed(country.Id), _config.City).Count, Is.GreaterThan(0), country.Id);
            }
        }

        [Test]
        public void Models_AllLoad()
        {
            var models = _config.Models;
            foreach (var asset in models.All())
            {
                Assert.That(asset, Is.Not.Null);
                var model = PropModel.Read(asset);
                Assert.That(model.Body.Positions.Count, Is.GreaterThan(0), asset.name);
                Assert.That(model.Body.Bounds.size.z, Is.GreaterThan(0f), asset.name);
            }

            Assert.That(PropModel.Read(models.Tank).Find("turret"), Is.Not.Null);
            Assert.That(CityModels.Load(models).Ready, Is.True);
        }

        [Test]
        public void SeaLanes_StayOffLand()
        {
            Assert.That(_config.Lanes.Count, Is.GreaterThan(0));
            foreach (var lane in _config.Lanes)
            {
                Assert.That(lane.Points.Length, Is.GreaterThanOrEqualTo(2), lane.Name);
                for (var i = 1; i < lane.Points.Length; i++)
                {
                    var from = GlobeMath.ToSphere(lane.Points[i - 1], 1f);
                    var to = GlobeMath.ToSphere(lane.Points[i], 1f);
                    var steps = Mathf.CeilToInt(Vector3.Angle(from, to) / SampleDegrees);
                    for (var step = 0; step <= steps; step++)
                    {
                        var geo = GlobeMath.ToGeo(Vector3.Slerp(from, to, (float)step / steps));
                        foreach (var country in _map.Countries)
                            Assert.That(country.Outline.Contains(geo), Is.False, $"{lane.Name} crosses {country.Id} at {geo}");
                    }
                }
            }
        }

        [Test]
        public void OilFields_LieInsideTheirCountry()
        {
            foreach (var entry in _config.Countries)
            {
                var country = _map.FindCountry(entry.CountryId);
                if (country == null)
                    continue;

                foreach (var field in entry.OilFields)
                    Assert.That(country.Outline.Contains(field), Is.True, $"{entry.CountryId} {field}");
            }
        }

        [Test]
        public void GlobePrefab_HasWiredProps()
        {
            var globe = AssetDatabase.LoadAssetAtPath<GameObject>(GlobePath);
            var props = globe.GetComponentInChildren<GlobeProps>(true);
            Assert.That(props, Is.Not.Null);

            var data = new SerializedObject(props);
            foreach (var field in new[] { "_config", "_palette", "_propMaterial", "_trailMaterial", "_flights", "_shipping" })
                Assert.That(data.FindProperty(field).objectReferenceValue, Is.Not.Null, field);
        }
    }
}
