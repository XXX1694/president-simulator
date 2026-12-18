using System.Collections.Generic;
using PresidentSimulator.Settings;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeProps : MonoBehaviour
    {
        private static readonly int GrowId = Shader.PropertyToID("_GlobePropsGrow");
        private static readonly int WindowColorId = Shader.PropertyToID("_WindowColor");
        private static readonly int WindowGlowId = Shader.PropertyToID("_WindowGlow");
        private static readonly int WindowShareId = Shader.PropertyToID("_WindowShare");
        private static readonly int TintId = Shader.PropertyToID("_BaseColor");
        private const int Seed = 2027;
        private const float RadarSpinJitter = 0.3f;
        private const float WakeOpacity = 0.55f;
        private const float TrailOpacity = 0.7f;
        private const float OilMarginDegrees = 1f;
        private const float SideOn = 90f;
        private const float FacingCamera = 180f;
        private const float HeadingJitter = 50f;
        private const int ScatterAttempts = 400;
        private const float FullTurn = 360f;

        [SerializeField] private GlobePropsConfig _config;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private Material _propMaterial;
        [SerializeField] private Material _trailMaterial;
        [SerializeField] private Material _shadowMaterial;
        [SerializeField] private Transform _flights;
        [SerializeField] private Transform _shipping;

        private readonly List<CitySite> _cities = new();
        private readonly List<PropFlight> _planes = new();
        private readonly List<PropVoyage> _ships = new();
        private readonly List<PropMotion> _motions = new();
        private readonly List<PropMotion> _playerMotions = new();
        private readonly List<GameObject> _shown = new();
        private readonly List<GameObject> _playerProps = new();
        private readonly List<Airport> _airports = new();
        private readonly List<GeoZone> _avoid = new();
        private readonly List<GeoZone> _labels = new();
        private readonly List<GeoZone> _capitals = new();
        private readonly List<GeoZone> _cityZones = new();
        private readonly List<GeoPolygon> _land = new();
        private readonly List<GeoZone> _blocked = new();
        private readonly HashSet<string> _partners = new();
        private readonly List<Mesh> _meshes = new();
        private readonly FlightPlanner _planner = new();

        private GlobeView _globe;
        private GlobeEffects _effects;
        private Transform _camera;
        private MaterialPropertyBlock _block;
        private System.Random _random;
        private readonly List<Mesh> _shipMeshes = new();

        private CityModels _cityModels;
        private Mesh _plane;
        private Mesh _pumpFrame;
        private Mesh _pumpBeam;
        private Mesh _tower;
        private Mesh _rotor;
        private Mesh _radarBase;
        private Mesh _radarDish;
        private float _grow = -1f;
        private bool _visible = true;
        private float _clock;
        private float _nextDeparture;
        private string _playerId;
        private int _posts = -1;
        private bool _wind;

        public bool Visible => _visible;
        public IReadOnlyList<GeoZone> Avoid => _avoid;

        private void Awake()
        {
            _globe = GetComponentInParent<GlobeView>();
            _effects = _globe != null ? _globe.Effects : null;
            _block = new MaterialPropertyBlock();
            _random = new System.Random(Seed);
            BuildMeshes();
            if (_globe == null)
                return;

            CollectAirports();
            CollectZones();
            BuildCities();
            BuildOil();
            BuildShips();
            BuildPlanes();
            _planner.Plan(_airports, null, _partners, _config.Weights);
            ApplyGrow(1f);
        }

        private void OnEnable()
        {
            SettingsService.Changed += OnSettingsChanged;
            if (_effects != null)
                _effects.Observed += Observe;
        }

        private void OnDisable()
        {
            SettingsService.Changed -= OnSettingsChanged;
            if (_effects != null)
                _effects.Observed -= Observe;
        }

        private void OnSettingsChanged(GameSettings settings)
        {
            if (_globe != null)
                ApplyGrow(_grow);
        }

        private void Start()
        {
            var main = Camera.main;
            _camera = main != null ? main.transform : null;
            LaunchInitialFlights();
        }

        private void OnDestroy()
        {
            foreach (var mesh in _meshes)
                Destroy(mesh);
            _meshes.Clear();
        }

        private void LateUpdate()
        {
            if (_globe == null)
                return;

            UpdateGrow();
            if (!_visible || MotionPreference.Reduced)
                return;

            var delta = Time.unscaledDeltaTime;
            _clock += delta;
            foreach (var motion in _motions)
                motion.Apply(_clock);
            foreach (var motion in _playerMotions)
                motion.Apply(_clock);
            UpdateFlights(delta);
            UpdateShips();
        }

        public void Observe(GameState state)
        {
            if (state == null || _globe == null)
                return;

            _partners.Clear();
            foreach (var relation in state.Relations)
            {
                if (relation.HasTrade || relation.HasSecurity)
                    _partners.Add(relation.CountryId);
            }

            var playerChanged = _playerId != state.CountryId;
            _playerId = state.CountryId;
            _planner.Plan(_airports, _playerId, _partners, _config.Weights);
            foreach (var city in _cities)
                RefreshCity(city, city.Id == _playerId ? state.Gdp : city.BaseEconomy);

            var posts = BorderPostRules.Count(state.Army, _config.ArmyPerPost, _config.Posts);
            var wind = state.ResearchedTechIds.Contains(_config.GreenTechId);
            if (playerChanged || posts != _posts || wind != _wind)
                RebuildPlayerProps(posts, wind);
        }

        private void BuildMeshes()
        {
            var models = _config.Models;
            _cityModels = CityModels.Load(models);
            var airliner = PropModel.Read(models.Airliner);
            _plane = Keep(airliner != null ? airliner.Body.ToMesh("Plane", 0, _config.PlaneLength, _config.VehicleTone) : PropMeshes.Plane(_palette));
            foreach (var asset in models.Ships)
            {
                var ship = PropModel.Read(asset);
                if (ship != null)
                    _shipMeshes.Add(Keep(ship.Body.ToMesh(asset.name, 0, _config.ShipLength, _config.VehicleTone)));
            }

            if (_shipMeshes.Count == 0)
                _shipMeshes.Add(Keep(PropMeshes.Ship(_palette)));
            _pumpFrame = Keep(PropMeshes.PumpFrame(_palette));
            _pumpBeam = Keep(PropMeshes.PumpBeam(_palette));
            _tower = Keep(PropMeshes.Tower(_palette));
            _rotor = Keep(PropMeshes.Rotor(_palette));
            _radarBase = Keep(PropMeshes.RadarBase(_palette));
            _radarDish = Keep(PropMeshes.RadarDish(_palette));
        }

        private Mesh Keep(Mesh mesh)
        {
            _meshes.Add(mesh);
            return mesh;
        }

        private void CollectAirports()
        {
            foreach (var country in _globe.Countries)
            {
                if (country.Country != null)
                    _airports.Add(new Airport(country.Country.Id, country.Country.CapitalPosition, country.Country.Neighbors));
            }
        }

        private void CollectZones()
        {
            foreach (var country in _globe.Countries)
            {
                var definition = country.Country;
                if (definition == null)
                    continue;

                var radius = CityRules.Radius(Economy(definition), _config.City) * Mathf.Rad2Deg + _config.CapitalMargin;
                _capitals.Add(GeoZone.Circle(definition.CapitalPosition, radius));
                var name = definition.DisplayName ?? string.Empty;
                _labels.Add(PropZoom.LabelZone(definition.LabelPosition, definition.LabelSize, name.Length, _config.Label));
            }

            _avoid.AddRange(_capitals);
            _avoid.AddRange(_labels);
            CollectCityZones();
        }

        private void CollectCityZones()
        {
            var positions = new List<Vector2>();
            var radii = new List<float>();
            foreach (var country in _globe.Countries)
            {
                if (country.Country == null)
                    continue;

                positions.Add(country.Country.CapitalPosition);
                _land.Add(country.Country.Outline);
                radii.Add(CityRules.Radius(Economy(country.Country), _config.City) * Mathf.Rad2Deg);
            }

            for (var i = 0; i < positions.Count; i++)
                _cityZones.Add(GeoZone.Circle(positions[i], CityRules.Share(positions[i], positions, radii[i])));
        }

        private double Economy(CountryDefinition definition)
        {
            var entry = _config.Find(definition.Id);
            return CityRules.Economy(entry != null ? entry.GdpBillions : 0f, definition.StartGdpBillions, definition.PopulationMillions, _config.BillionsPerMillion);
        }

        private void BuildCities()
        {
            foreach (var country in _globe.Countries)
            {
                var definition = country.Country;
                if (definition == null)
                    continue;

                var item = Place("City", country.transform, definition.CapitalPosition, 0f, 1f);
                var filter = item.AddComponent<MeshFilter>();
                var renderer = Render(item);
                var city = new CitySite(country, filter, renderer, ShadowFilter(item.transform), Economy(definition));
                _cities.Add(city);
                RefreshCity(city, city.BaseEconomy);
            }
        }

        private void RefreshCity(CitySite city, double economy)
        {
            var count = CityRules.BuildingCount(economy, _config.City);
            if (count != city.Buildings)
            {
                var old = city.Filter.sharedMesh;
                var plan = CityRules.Plan(economy, CityRules.Seed(city.Id), _config.City, city.Country.Country.CapitalPosition, Blocked(city), _land);
                city.Filter.sharedMesh = Keep(_cityModels.Ready ? PropMeshes.City(plan, _cityModels, CityRules.Seed(city.Id), _config.City, _config.CityTone) : PropMeshes.City(plan, _palette));
                Replace(city.Shadow, PropMeshes.CityShadow(plan, _config.Shadow));
                city.Buildings = count;
                Release(old);
            }

            var player = city.Id == _playerId;
            city.Renderer.GetPropertyBlock(_block);
            _block.SetColor(WindowColorId, player ? _palette.Accent : _palette.Warning);
            _block.SetFloat(WindowGlowId, player ? _config.PlayerGlow : _config.OtherGlow);
            _block.SetFloat(WindowShareId, _config.WindowShare);
            _block.SetColor(TintId, player ? Color.Lerp(Color.white, _palette.Accent, _config.PlayerTint) : Color.white);
            city.Renderer.SetPropertyBlock(_block);
        }

        private List<GeoZone> Blocked(CitySite city)
        {
            _blocked.Clear();
            _blocked.AddRange(_labels);
            var index = _cities.IndexOf(city);
            for (var i = 0; i < _cityZones.Count; i++)
            {
                if (i != index || index < 0)
                    _blocked.Add(_cityZones[i]);
            }

            return _blocked;
        }

        private void BuildOil()
        {
            foreach (var country in _globe.Countries)
            {
                var definition = country.Country;
                if (definition == null)
                    continue;

                var entry = _config.Find(definition.Id);
                var oil = (entry != null && entry.Oil) || definition.ResourceShare >= _config.OilShare;
                if (!oil)
                    continue;

                var random = new System.Random(CityRules.Seed(definition.Id));
                var fields = entry != null && entry.OilFields.Length > 0
                    ? new List<Vector2>(entry.OilFields)
                    : GeoScatter.Scatter(definition.Outline, 1, random, _avoid, 0f, OilMarginDegrees, ScatterAttempts);
                foreach (var field in fields)
                    BuildOilField(country, field, random);
            }
        }

        private void BuildOilField(GlobeCountry country, Vector2 field, System.Random random)
        {
            var row = Quaternion.Euler(0f, 0f, (float)random.NextDouble() * FullTurn) * Vector2.right;
            for (var i = 0; i < _config.PumpsPerField; i++)
            {
                var step = GeoScatter.RowStep(i, _config.PumpsPerField, _config.PumpSpacing);
                var spot = GeoScatter.Offset(field, row.x * step, row.y * step);
                if (!country.Country.Outline.Contains(spot) || !GeoScatter.IsFree(spot, _avoid))
                    continue;

                var heading = SideOn + Jitter(random);
                var pump = Place("Pumpjack", country.transform, spot, heading, _config.FacilityScale);
                Mesh(pump, _pumpFrame);
                var beam = Child(pump.transform, "Beam", new Vector3(0f, PropMeshes.PumpPivot, 0f));
                Mesh(beam, _pumpBeam);
                _motions.Add(PropMotion.Nod(beam.transform, Vector3.right, _config.PumpSwing, _config.PumpSeconds, (float)random.NextDouble()));
            }
        }

        private void RebuildPlayerProps(int posts, bool wind)
        {
            foreach (var item in _playerProps)
            {
                _shown.Remove(item);
                Destroy(item);
            }

            _playerProps.Clear();
            _playerMotions.Clear();
            _posts = posts;
            _wind = wind;
            var player = FindCountry(_playerId);
            if (player == null)
                return;

            BuildPosts(player, posts);
            if (wind)
                BuildWindFarm(player);
            SetShown(_visible);
        }

        private void BuildPosts(GlobeCountry player, int count)
        {
            var neighbors = new List<GeoPolygon>();
            foreach (var id in player.Country.Neighbors)
            {
                var neighbor = FindCountry(id);
                if (neighbor != null && neighbor.Country.Outline != null)
                    neighbors.Add(neighbor.Country.Outline);
            }

            var candidates = BorderPostRules.Candidates(player.Country.Outline, neighbors, _config.PostStep, _config.PostInset, _config.PostNear, _avoid);
            var random = new System.Random(CityRules.Seed(player.Country.Id));
            foreach (var site in BorderPostRules.Spread(candidates, count))
            {
                var radar = Place("Radar", player.transform, site, (float)random.NextDouble() * FullTurn, _config.FacilityScale);
                Mesh(radar, _radarBase);
                var dish = Child(radar.transform, "Dish", PropMeshes.DishAnchor);
                Mesh(dish, _radarDish);
                var speed = _config.RadarDegreesPerSecond * (1f + ((float)random.NextDouble() - 0.5f) * RadarSpinJitter);
                _playerMotions.Add(PropMotion.Spin(dish.transform, Vector3.up, speed, (float)random.NextDouble()));
                _playerProps.Add(radar);
            }
        }

        private void BuildWindFarm(GlobeCountry player)
        {
            var random = new System.Random(CityRules.Seed(player.Country.Id) + 1);
            var sites = GeoScatter.Scatter(player.Country.Outline, 1, random, _avoid, 0f, OilMarginDegrees, ScatterAttempts);
            if (sites.Count == 0)
                return;

            var heading = FacingCamera + Jitter(random) * 0.5f;
            var row = Quaternion.Euler(0f, 0f, Jitter(random)) * Vector2.right;
            for (var i = 0; i < _config.Turbines; i++)
            {
                var step = GeoScatter.RowStep(i, _config.Turbines, _config.TurbineSpacing);
                var spot = GeoScatter.Offset(sites[0], row.x * step, row.y * step);
                if (!player.Country.Outline.Contains(spot) || !GeoScatter.IsFree(spot, _avoid))
                    continue;

                var turbine = Place("Turbine", player.transform, spot, heading, _config.FacilityScale);
                Mesh(turbine, _tower);
                var rotor = Child(turbine.transform, "Rotor", new Vector3(0f, PropMeshes.RotorHeight, PropMeshes.RotorForward));
                Mesh(rotor, _rotor);
                _playerMotions.Add(PropMotion.Spin(rotor.transform, Vector3.forward, _config.RotorDegreesPerSecond, (float)random.NextDouble()));
                _playerProps.Add(turbine);
            }
        }

        private void BuildShips()
        {
            foreach (var lane in _config.Lanes)
            {
                if (lane.Points.Length < 2 || lane.Ships <= 0)
                    continue;

                var path = new LanePath(lane.Points);
                for (var i = 0; i < lane.Ships; i++)
                {
                    var start = (i + (float)_random.NextDouble() * 0.5f) / lane.Ships * path.Length * 2f;
                    var body = new GameObject("Ship");
                    body.transform.SetParent(_shipping, false);
                    Mesh(body, _shipMeshes[_random.Next(_shipMeshes.Count)]);
                    var wake = Trail("Wake", _shipping, _config.TrailPoints, _config.WakeWidth, _palette.GoldBright);
                    _ships.Add(new PropVoyage(body.transform, wake, path, start, _config.TrailPoints));
                }
            }

            _shown.Add(_shipping.gameObject);
            UpdateShips();
        }

        private void BuildPlanes()
        {
            for (var i = 0; i < _config.Planes; i++)
            {
                var body = new GameObject("Plane");
                body.transform.SetParent(_flights, false);
                Mesh(body, _plane);
                var trail = Trail("Contrail", _flights, _config.TrailPoints, _config.TrailWidth, _palette.GoldBright);
                var flight = new PropFlight(body.transform, trail, _config.TrailPoints);
                flight.Land();
                _planes.Add(flight);
            }

            _shown.Add(_flights.gameObject);
        }

        private void LaunchInitialFlights()
        {
            for (var i = 0; i < _planes.Count / 2; i++)
                Depart((float)_random.NextDouble());
            ScheduleDeparture();
        }

        private void UpdateFlights(float delta)
        {
            foreach (var flight in _planes)
            {
                if (!flight.Active)
                    continue;

                flight.Elapsed += delta;
                if (flight.Elapsed >= flight.Duration)
                {
                    flight.Land();
                    continue;
                }

                Fly(flight);
            }

            if (_clock < _nextDeparture)
                return;

            Depart(0f);
            ScheduleDeparture();
        }

        private void ScheduleDeparture()
        {
            var range = _config.DepartureSeconds;
            _nextDeparture = _clock + Mathf.Lerp(range.x, range.y, (float)_random.NextDouble());
        }

        private void Depart(float progress)
        {
            var flight = IdlePlane();
            if (flight == null || !_planner.TryPick(_random.NextDouble(), out var route))
                return;

            var from = _airports[route.From].Position;
            var to = _airports[route.To].Position;
            var duration = FlightPlanner.Duration(from, to, _config.FlightDegreesPerSecond);
            flight.Launch(from, to, _config.CruiseHeight(from, to), duration, duration * progress);
            Fly(flight);
        }

        private PropFlight IdlePlane()
        {
            foreach (var flight in _planes)
            {
                if (!flight.Active)
                    return flight;
            }

            return null;
        }

        private void Fly(PropFlight flight)
        {
            var t = flight.Progress;
            var position = PropPath.Flight(flight.From, flight.To, t, _config.FlightLift, flight.Height);
            var ahead = PropPath.Flight(flight.From, flight.To, Mathf.Min(t + 0.01f, 1f), _config.FlightLift, flight.Height);
            var forward = t < 0.99f ? ahead - position : position - PropPath.Flight(flight.From, flight.To, t - 0.01f, _config.FlightLift, flight.Height);
            flight.Body.SetLocalPositionAndRotation(position, Quaternion.LookRotation(forward.normalized, position.normalized));
            var appear = PropPath.Appear(t, _config.AppearShare);
            flight.Body.localScale = Vector3.one * (appear * _config.VehicleScale);
            var points = flight.Points;
            var last = points.Length - 1;
            for (var i = 0; i <= last; i++)
            {
                var back = Mathf.Max(0f, t - _config.TrailShare * (last - i) / last);
                points[i] = PropPath.Flight(flight.From, flight.To, back, _config.FlightLift, flight.Height);
            }

            flight.Trail.SetPositions(points);
            Fade(flight.Trail, appear * TrailOpacity);
        }

        private void UpdateShips()
        {
            var speed = _config.ShipDegreesPerSecond;
            foreach (var ship in _ships)
            {
                var travelled = ship.Start + _clock * speed;
                var position = ship.Lane.Sample(travelled, out var forward, out var progress);
                var surface = position * _config.WaterLevel;
                ship.Body.SetLocalPositionAndRotation(surface, PropPath.Facing(surface, forward));
                var dock = Mathf.Min(_config.DockShare, 0.5f);
                var appear = PropPath.Appear(progress, dock);
                ship.Body.localScale = Vector3.one * (appear * _config.VehicleScale);
                var points = ship.Points;
                var last = points.Length - 1;
                for (var i = 0; i <= last; i++)
                {
                    var wakePoint = ship.Lane.Sample(travelled - _config.WakeDegrees * (last - i) / last, out _, out _);
                    points[i] = wakePoint * _config.WaterLevel;
                }

                ship.Wake.SetPositions(points);
                Fade(ship.Wake, appear * WakeOpacity);
            }
        }

        private void UpdateGrow()
        {
            var height = _camera != null ? Vector3.Distance(_camera.position, transform.position) / Mathf.Max(transform.lossyScale.x, Mathf.Epsilon) - 1f : 0f;
            var grow = PropZoom.Grow(height, _config.FadeHeights);
            if (!Mathf.Approximately(grow, _grow))
                ApplyGrow(grow);
        }

        private void ApplyGrow(float grow)
        {
            _grow = grow;
            Shader.SetGlobalFloat(GrowId, grow);
            var visible = grow > 0f && SettingsService.Current.GlobeProps;
            if (visible != _visible)
                SetShown(visible);
        }

        private void SetShown(bool visible)
        {
            _visible = visible;
            foreach (var item in _shown)
            {
                if (item != null && item.activeSelf != visible)
                    item.SetActive(visible);
            }
        }

        private GameObject Place(string name, Transform parent, Vector2 geo, float heading, float scale)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            item.transform.SetLocalPositionAndRotation(GlobeMath.ToSphere(geo, _config.Surface), PropPath.Heading(geo, heading));
            item.transform.localScale = Vector3.one * scale;
            _shown.Add(item);
            return item;
        }

        private static float Jitter(System.Random random) => ((float)random.NextDouble() - 0.5f) * HeadingJitter;

        private static GameObject Child(Transform parent, string name, Vector3 position)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            return item;
        }

        private void Mesh(GameObject item, Mesh mesh)
        {
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            Render(item);
        }

        private MeshFilter ShadowFilter(Transform parent)
        {
            var item = new GameObject("Shadow");
            item.transform.SetParent(parent, false);
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _shadowMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return item.AddComponent<MeshFilter>();
        }

        private void Replace(MeshFilter filter, Mesh mesh)
        {
            var old = filter.sharedMesh;
            filter.sharedMesh = Keep(mesh);
            Release(old);
        }

        private void Release(Mesh mesh)
        {
            if (mesh == null)
                return;

            _meshes.Remove(mesh);
            Destroy(mesh);
        }

        private MeshRenderer Render(GameObject item)
        {
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = _propMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }

        private LineRenderer Trail(string name, Transform parent, int points, float width, Color color)
        {
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            var line = item.AddComponent<LineRenderer>();
            line.sharedMaterial = _trailMaterial;
            line.useWorldSpace = false;
            line.positionCount = points;
            line.widthMultiplier = width;
            line.numCapVertices = 0;
            line.textureMode = LineTextureMode.Stretch;
            line.alignment = LineAlignment.View;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.startColor = color;
            line.endColor = color;
            return line;
        }

        private static void Fade(LineRenderer line, float alpha)
        {
            var color = line.startColor;
            color.a = alpha;
            line.startColor = color;
            line.endColor = color;
        }

        private GlobeCountry FindCountry(string id)
        {
            foreach (var country in _globe.Countries)
            {
                if (country.Country != null && country.Country.Id == id)
                    return country;
            }

            return null;
        }
    }
}
