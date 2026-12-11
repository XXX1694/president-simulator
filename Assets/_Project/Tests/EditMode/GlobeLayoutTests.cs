using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Globe;
using PresidentSimulator.World;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class GlobeLayoutTests
    {
        private const string GlobePrefab = "Assets/_Project/Prefabs/Globe/Globe.prefab";
        private const string BadgeName = "Flag";
        private const string DiscProperty = "_Disc";
        private const float StartDistance = 2.2f;
        private const float FieldOfView = 35f;
        private const float Aspect = 16f / 9f;
        private const float QuadHalfSize = 0.5f;
        private const int CircleSteps = 24;
        private const float MinFacing = 0.5f;

        private GameObject _globe;
        private GameObject _cameraObject;
        private Camera _camera;
        private GlobeView _view;
        private GlobeCountry[] _countries;

        [SetUp]
        public void CreateGlobe()
        {
            _globe = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(GlobePrefab));
            _cameraObject = new GameObject("Camera");
            _camera = _cameraObject.AddComponent<Camera>();
            _camera.fieldOfView = FieldOfView;
            _camera.aspect = Aspect;
            _view = _globe.GetComponent<GlobeView>();
            var view = new SerializedObject(_view);
            view.FindProperty("_camera").objectReferenceValue = _camera;
            view.ApplyModifiedPropertiesWithoutUndo();
            _countries = _globe.GetComponentsInChildren<GlobeCountry>(true);
        }

        [TearDown]
        public void DestroyGlobe()
        {
            Object.DestroyImmediate(_globe);
            Object.DestroyImmediate(_cameraObject);
        }

        [Test]
        public void Badges_FaceUpAndSouth()
        {
            foreach (var country in _countries)
            {
                var badge = Badge(country).transform;
                var up = badge.position.normalized;
                var south = -Vector3.ProjectOnPlane(Vector3.up, up).normalized;
                var facing = -badge.forward;

                Assert.That(Vector3.Dot(facing, up), Is.GreaterThan(0f), country.Country.Id);
                Assert.That(Vector3.Dot(facing, south), Is.GreaterThan(0f), country.Country.Id);
                Assert.That(Vector3.Dot(badge.up, Vector3.up), Is.GreaterThan(0f), country.Country.Id);
            }
        }

        [Test]
        public void Labels_AreNotCoveredByMarkersAtStartZoom()
        {
            var covered = new List<string>();
            foreach (var player in _countries)
            {
                if (!player.Country.IsPlayable)
                    continue;

                _view.SetPlayer(player.Country);
                _view.Focus(player.Country.LabelPosition, StartDistance);
                foreach (var labelOwner in _countries)
                {
                    if (!IsShownAtStartZoom(labelOwner, labelOwner == player) || Facing(labelOwner) < MinFacing)
                        continue;

                    var label = LabelRect(labelOwner);
                    foreach (var pinOwner in _countries)
                    {
                        if (label.Overlaps(BadgeRect(pinOwner)))
                            covered.Add($"{player.Country.Id}: {labelOwner.Country.Id} label under {pinOwner.Country.Id} marker");
                    }
                }
            }

            Assert.That(covered, Is.Empty);
        }

        private bool IsShownAtStartZoom(GlobeCountry country, bool isPlayer)
        {
            var visibility = new SerializedObject(_view).FindProperty("_labelVisibility").floatValue;
            return GlobeMath.LabelVisible(country.Country.LabelSize, StartDistance - 1f, visibility, isPlayer);
        }

        private float Facing(GlobeCountry country)
        {
            var point = Label(country).transform.position;
            return Vector3.Dot(point.normalized, (_camera.transform.position - point).normalized);
        }

        private static TMP_Text Label(GlobeCountry country) => (TMP_Text)new SerializedObject(country).FindProperty("_label").objectReferenceValue;

        private Rect LabelRect(GlobeCountry country)
        {
            var label = Label(country);
            label.ForceMeshUpdate();
            var bounds = label.textBounds;
            var points = new List<Vector3>
            {
                label.transform.TransformPoint(new Vector3(bounds.min.x, bounds.min.y, 0f)),
                label.transform.TransformPoint(new Vector3(bounds.min.x, bounds.max.y, 0f)),
                label.transform.TransformPoint(new Vector3(bounds.max.x, bounds.min.y, 0f)),
                label.transform.TransformPoint(new Vector3(bounds.max.x, bounds.max.y, 0f))
            };
            return ScreenRect(points);
        }

        private Rect BadgeRect(GlobeCountry country)
        {
            var badge = Badge(country);
            var radius = QuadHalfSize * badge.sharedMaterial.GetFloat(DiscProperty);
            var points = new List<Vector3>();
            for (var step = 0; step < CircleSteps; step++)
            {
                var angle = step * Mathf.PI * 2f / CircleSteps;
                points.Add(badge.transform.TransformPoint(new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius));
            }

            return ScreenRect(points);
        }

        private Rect ScreenRect(List<Vector3> points)
        {
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            foreach (var point in points)
            {
                Vector2 view = _camera.WorldToViewportPoint(point);
                min = Vector2.Min(min, view);
                max = Vector2.Max(max, view);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private static MeshRenderer Badge(GlobeCountry country)
        {
            var pin = (FlagPin)new SerializedObject(country).FindProperty("_pin").objectReferenceValue;
            foreach (var renderer in pin.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (renderer.name == BadgeName)
                    return renderer;
            }

            return null;
        }
    }
}
