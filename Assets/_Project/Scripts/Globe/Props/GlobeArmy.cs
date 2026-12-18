using System.Collections.Generic;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeArmy : MonoBehaviour
    {
        private const float FullTurn = 360f;
        private const float AheadDegrees = 0.05f;
        private const float BaseMargin = 0.3f;
        private const float WingmanLag = 3f;
        private const int Seed = 4049;
        private const float RouteTail = 0.3f;
        private const string TurretPart = "turret";
        private const float CampRow = 0.6f;

        [SerializeField] private GlobePropsConfig _config;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private Material _propMaterial;
        [SerializeField] private Material _lineMaterial;
        [SerializeField] private Material _shadowMaterial;

        private readonly List<Mesh> _meshes = new();
        private readonly List<PropMotion> _motions = new();
        private readonly List<ArmyUnit> _units = new();
        private readonly List<ArmyFlyer> _flyers = new();
        private readonly List<Vector2> _previous = new();
        private readonly Dictionary<Mesh, Mesh> _shadows = new();

        private GlobeView _globe;
        private GlobeEffects _effects;
        private GlobeProps _props;
        private Transform _root;
        private Mesh _tank;
        private Mesh _turret;
        private Mesh _launcher;
        private Mesh _tubes;
        private Mesh _hangar;
        private Mesh _tent;
        private Mesh _jet;
        private Mesh _drone;
        private Mesh _helicopter;
        private Vector3 _turretPivot;
        private Vector3 _tubesMount;
        private ArmyLook _look;
        private float _clock;
        private float _marchStart;
        private bool _marching;

        private ArmyProps Army => _config.Army;

        private void Awake()
        {
            _globe = GetComponentInParent<GlobeView>();
            _effects = _globe != null ? _globe.Effects : null;
            _props = GetComponent<GlobeProps>();
            _root = new GameObject("Army").transform;
            _root.SetParent(transform, false);
            BuildMeshes();
        }

        private void OnEnable()
        {
            if (_effects != null)
                _effects.Observed += Observe;
        }

        private void OnDisable()
        {
            if (_effects != null)
                _effects.Observed -= Observe;
        }

        private void OnDestroy()
        {
            foreach (var mesh in _meshes)
                Destroy(mesh);
            _meshes.Clear();
            _shadows.Clear();
        }

        private void LateUpdate()
        {
            var visible = _props == null || _props.Visible;
            if (_root.gameObject.activeSelf != visible)
                _root.gameObject.SetActive(visible);
            if (!visible)
                return;

            var reduced = MotionPreference.Reduced;
            if (!reduced)
                _clock += Time.unscaledDeltaTime;

            if (_marching)
            {
                var progress = reduced ? 1f : ArmyDisplayRules.March(_clock - _marchStart, Army.MarchSeconds);
                foreach (var unit in _units)
                    unit.Apply(progress);
                _marching = progress < 1f;
            }

            if (reduced)
                return;

            foreach (var motion in _motions)
                motion.Apply(_clock);
            foreach (var flyer in _flyers)
                flyer.Apply(_clock);
        }

        public void Observe(GameState state)
        {
            if (state == null || _globe == null)
                return;

            var look = ArmyLook.From(state, Army);
            if (look.Equals(_look))
                return;

            var march = _look.PlayerId == look.PlayerId && _look.DeployedId != look.DeployedId && !MotionPreference.Reduced;
            _previous.Clear();
            if (march)
            {
                foreach (var unit in _units)
                    _previous.Add(unit.Destination);
            }

            _look = look;
            Rebuild();
            _marching = _previous.Count > 0;
            _marchStart = _clock;
            foreach (var unit in _units)
                unit.Apply(_marching ? 0f : 1f);
            foreach (var flyer in _flyers)
                flyer.Apply(_clock);
        }

        private void BuildMeshes()
        {
            var models = _config.Models;
            var tank = PropModel.Read(models.Tank);
            var turret = tank.Find(TurretPart);
            _tank = Keep(tank.Body.ToMesh("Tank", 0, Army.TankLength, _config.VehicleTone));
            _turret = Keep(turret.ToMesh("Turret", 0, Army.TankLength, _config.VehicleTone));
            _turretPivot = turret.Pivot * Army.TankLength;
            _launcher = Keep(Model(models.Launcher, "Launcher", Army.LauncherLength));
            _tubes = Keep(ArmyMeshes.LauncherTubes(_palette));
            _tubesMount = Army.LauncherMount * Army.LauncherLength;
            _hangar = Keep(Model(models.Hangar, "Hangar", Army.HangarLength));
            _tent = Keep(Model(models.Tent, "Tent", Army.TentLength));
            _jet = Keep(Model(models.Jet, "Jet", Army.JetLength));
            _helicopter = Keep(Model(models.Helicopter, "Helicopter", Army.HelicopterLength));
            _drone = Keep(Model(models.Drone, "Drone", Army.DroneLength));
            foreach (var ground in new[] { _tank, _launcher, _tent, _hangar })
                _shadows[ground] = Keep(PropMeshes.Shadow(ground.bounds, _config.Shadow));
        }

        private Mesh Model(TextAsset asset, string name, float length) => PropModel.Read(asset).Body.ToMesh(name, 0, length, _config.VehicleTone);

        private Mesh Keep(Mesh mesh)
        {
            _meshes.Add(mesh);
            return mesh;
        }

        private void Rebuild()
        {
            for (var i = _root.childCount - 1; i >= 0; i--)
                Destroy(_root.GetChild(i).gameObject);
            _motions.Clear();
            _units.Clear();
            _flyers.Clear();

            var player = FindCountry(_look.PlayerId);
            if (player == null)
                return;

            var random = new System.Random(Seed + CityRules.Seed(player.Id));
            var capital = player.CapitalPosition;
            var avoid = _props != null ? _props.Avoid : null;
            var site = ArmyDisplayRules.BaseSite(player.Outline, capital, Army.BaseDistance, Army.BaseTries, BaseMargin, avoid);
            var outward = ArmyDisplayRules.Direction(capital, site);
            BuildBase(site, outward, random);

            var deployed = TryCamp(player, avoid, out var camp, out var front);
            if (deployed)
                BuildCamp(site, camp, front, random);
            else if (_look.Parade)
                BuildParadeColumn(capital);
            else
                BuildTanks(site, outward, Army.RowGap, random);

            if (_look.Parade)
                BuildFlyover(capital);
            BuildPatrols(capital);
            if (_look.Drones)
                AddFlyer("Drone", _drone, deployed ? camp : site, Army.DroneRadius, Army.DroneHeight, Army.DroneDegreesPerSecond, (float)random.NextDouble() * FullTurn);
            if (deployed)
                AddFlyer("Helicopter", _helicopter, camp, Army.HelicopterRadius, Army.HelicopterHeight, Army.HelicopterDegreesPerSecond, (float)random.NextDouble() * FullTurn);
        }

        private void BuildBase(Vector2 site, Vector2 outward, System.Random random)
        {
            Place("Hangar", _hangar, site, outward);
            if (!_look.AirDefense)
                return;

            for (var i = 0; i < Army.Launchers; i++)
            {
                var spot = ArmyDisplayRules.Slot(site, outward, i, Army.Launchers, Army.Spacing * 2f, -Army.RowGap);
                var launcher = Place("Launcher", _launcher, spot, outward);
                launcher.transform.localScale *= Army.GroundScale;
                var tubes = Child(launcher.transform, "Tubes", _tubes, _tubesMount);
                _motions.Add(PropMotion.Nod(tubes, Vector3.up, Army.LauncherSwing, Army.LauncherSeconds, (float)random.NextDouble()));
            }
        }

        private bool TryCamp(CountryDefinition player, IReadOnlyList<GeoZone> avoid, out Vector2 camp, out Vector2 front)
        {
            camp = default;
            front = default;
            if (!_look.Deployed)
                return false;

            var neighbor = FindCountry(_look.DeployedId);
            if (neighbor == null || neighbor.Outline == null)
                return false;

            var candidates = BorderPostRules.Candidates(player.Outline, new[] { neighbor.Outline }, _config.PostStep, _config.PostInset, _config.PostNear, avoid);
            if (!ArmyDisplayRules.TryClosest(candidates, neighbor.CapitalPosition, out camp))
                return false;

            front = ArmyDisplayRules.Direction(camp, neighbor.CapitalPosition);
            return true;
        }

        private void BuildCamp(Vector2 site, Vector2 camp, Vector2 front, System.Random random)
        {
            for (var i = 0; i < Army.Tents; i++)
                Place("Tent", _tent, ArmyDisplayRules.Slot(camp, front, i, Army.Tents, Army.Spacing, -Army.RowGap * CampRow), front);
            BuildTanks(camp, front, Army.RowGap * CampRow, random);
            BuildRoute(site, camp);
        }

        private void BuildTanks(Vector2 site, Vector2 forward, float ahead, System.Random random)
        {
            var count = _look.Vehicles;
            for (var i = 0; i < count; i++)
            {
                var slot = ArmyDisplayRules.Slot(site, forward, i, count, Army.Spacing, ahead);
                var tank = Place("Tank", _tank, slot, forward);
                tank.transform.localScale *= Army.GroundScale;
                var turret = Child(tank.transform, "Turret", _turret, _turretPivot);
                _motions.Add(PropMotion.Nod(turret, Vector3.up, Army.TurretSwing, Army.TurretSeconds, (float)random.NextDouble()));
                var from = _previous.Count > 0 ? _previous[Mathf.Min(i, _previous.Count - 1)] : slot;
                _units.Add(new ArmyUnit(tank.transform, from, slot, tank.transform.localRotation, _config.Surface));
            }
        }

        private void BuildParadeColumn(Vector2 capital)
        {
            var gap = Army.FormationGap / Mathf.Max(Army.ParadeRadius, Mathf.Epsilon) * Mathf.Rad2Deg;
            for (var i = 0; i < _look.Vehicles; i++)
            {
                var tank = Item("Tank", _tank);
                tank.transform.localScale *= Army.GroundScale;
                Ground(tank.transform, _tank);
                Child(tank.transform, "Turret", _turret, _turretPivot);
                _flyers.Add(new ArmyFlyer(tank.transform, capital, Army.ParadeRadius, _config.Surface, Army.ParadeDegreesPerSecond, -i * gap));
            }
        }

        private void BuildFlyover(Vector2 capital)
        {
            for (var i = 0; i < Army.Formation; i++)
            {
                var side = i % 2 == 0 ? 1f : -1f;
                var rank = (i + 1) / 2;
                var radius = Army.FlyoverRadius + side * rank * Army.FormationGap;
                AddFlyer("Jet", _jet, capital, radius, Army.FlyoverHeight, Army.FlyoverDegreesPerSecond, -rank * WingmanLag);
            }
        }

        private void BuildPatrols(Vector2 capital)
        {
            for (var i = 0; i < _look.Patrols; i++)
                AddFlyer("Jet", _jet, capital, Army.PatrolRadius, Army.PatrolHeight, Army.PatrolDegreesPerSecond, i * FullTurn / Mathf.Max(_look.Patrols, 1));
        }

        private void AddFlyer(string name, Mesh mesh, Vector2 center, float radius, float height, float degreesPerSecond, float phase)
        {
            var item = Item(name, mesh);
            item.transform.localScale = Vector3.one * _config.VehicleScale;
            _flyers.Add(new ArmyFlyer(item.transform, center, radius, 1f + height, degreesPerSecond, phase));
        }

        private void BuildRoute(Vector2 from, Vector2 to)
        {
            var item = new GameObject("Route");
            item.transform.SetParent(_root, false);
            var line = item.AddComponent<LineRenderer>();
            line.sharedMaterial = _lineMaterial;
            line.useWorldSpace = false;
            line.widthMultiplier = Army.RouteWidth;
            line.numCapVertices = 0;
            line.alignment = LineAlignment.View;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            var color = _palette.GoldBright;
            color.a = Army.RouteOpacity;
            line.startColor = new Color(color.r, color.g, color.b, color.a * RouteTail);
            line.endColor = color;
            var points = new Vector3[Army.RoutePoints];
            for (var i = 0; i < points.Length; i++)
                points[i] = GlobeMath.ToSphere(Vector2.Lerp(from, to, i / (points.Length - 1f)), _config.Surface + Army.RouteLift);
            line.positionCount = points.Length;
            line.SetPositions(points);
        }

        private GameObject Place(string name, Mesh mesh, Vector2 geo, Vector2 forward)
        {
            var item = Item(name, mesh);
            var position = GlobeMath.ToSphere(geo, _config.Surface);
            var ahead = GeoScatter.Offset(geo, forward.x * AheadDegrees, forward.y * AheadDegrees);
            var direction = GlobeMath.ToSphere(ahead, _config.Surface) - position;
            item.transform.SetLocalPositionAndRotation(position, PropPath.Facing(position, direction));
            item.transform.localScale = Vector3.one * _config.FacilityScale;
            Ground(item.transform, mesh);
            return item;
        }

        private void Ground(Transform item, Mesh mesh)
        {
            if (!_shadows.TryGetValue(mesh, out var shadow))
                return;

            var child = new GameObject("Shadow");
            child.transform.SetParent(item, false);
            child.AddComponent<MeshFilter>().sharedMesh = shadow;
            var renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _shadowMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        private GameObject Item(string name, Mesh mesh)
        {
            var item = new GameObject(name);
            item.transform.SetParent(_root, false);
            item.transform.localScale = Vector3.one * _config.FacilityScale;
            Render(item, mesh);
            return item;
        }

        private Transform Child(Transform parent, string name, Mesh mesh, Vector3 position)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            Render(item, mesh);
            return item.transform;
        }

        private void Render(GameObject item, Mesh mesh)
        {
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _propMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        private CountryDefinition FindCountry(string id)
        {
            foreach (var country in _globe.Countries)
            {
                if (country.Country != null && country.Country.Id == id)
                    return country.Country;
            }

            return null;
        }
    }
}
