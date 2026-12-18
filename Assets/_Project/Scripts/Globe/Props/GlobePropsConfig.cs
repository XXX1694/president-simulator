using System;
using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [CreateAssetMenu(menuName = "President Simulator/Globe props", fileName = "GlobeProps")]
    public sealed class GlobePropsConfig : ScriptableObject
    {
        [Header("Zoom")]
        [SerializeField] private Vector2 _fadeHeights = new(1.35f, 1.9f);
        [SerializeField, Min(1f)] private float _surface = 1.003f;
        [SerializeField] private LabelFootprint _label = new();
        [SerializeField, Min(0f)] private float _capitalMargin = 0.6f;
        [SerializeField, Min(0.1f)] private float _vehicleScale = 2.2f;
        [SerializeField, Min(0.1f)] private float _facilityScale = 2.2f;

        [Header("Cities")]
        [SerializeField] private CityProfile _city = new();
        [SerializeField, Min(0f)] private float _billionsPerMillion = 6f;
        [SerializeField, Min(0f)] private float _playerGlow = 2.2f;
        [SerializeField, Min(0f)] private float _otherGlow = 0.9f;
        [SerializeField, Range(0f, 1f)] private float _windowShare = 0.55f;
        [SerializeField, Range(0f, 1f)] private float _playerTint = 0.35f;

        [Header("Countries")]
        [SerializeField] private CountryProps[] _countries = Array.Empty<CountryProps>();

        [Header("Oil")]
        [SerializeField, Range(0f, 0.2f)] private float _oilShare = 0.02f;
        [SerializeField, Min(1)] private int _pumpsPerField = 2;
        [SerializeField, Min(0f)] private float _pumpSpacing = 1.3f;
        [SerializeField, Min(0.01f)] private float _pumpSeconds = 2.4f;
        [SerializeField, Range(0f, 45f)] private float _pumpSwing = 16f;

        [Header("Wind")]
        [SerializeField] private string _greenTechId = "GreenEnergy";
        [SerializeField, Min(1)] private int _turbines = 5;
        [SerializeField, Min(0f)] private float _turbineSpacing = 0.75f;
        [SerializeField] private float _rotorDegreesPerSecond = 90f;

        [Header("Border posts")]
        [SerializeField, Min(1f)] private float _armyPerPost = 20f;
        [SerializeField] private Vector2Int _posts = new(1, 5);
        [SerializeField, Min(0.05f)] private float _postStep = 0.5f;
        [SerializeField, Min(0f)] private float _postInset = 0.9f;
        [SerializeField, Min(0f)] private float _postNear = 0.6f;
        [SerializeField] private float _radarDegreesPerSecond = 60f;

        [Header("Flights")]
        [SerializeField] private FlightWeights _weights = new();
        [SerializeField, Min(0)] private int _planes = 7;
        [SerializeField] private Vector2 _departureSeconds = new(1.2f, 3.2f);
        [SerializeField, Min(0.01f)] private float _flightDegreesPerSecond = 1.6f;
        [SerializeField, Min(0f)] private float _flightLift = 0.008f;
        [SerializeField] private Vector2 _cruise = new(0.016f, 0.036f);
        [SerializeField, Min(0f)] private float _cruisePerDegree = 0.0011f;
        [SerializeField, Range(0.01f, 0.5f)] private float _appearShare = 0.08f;
        [SerializeField, Min(2)] private int _trailPoints = 14;
        [SerializeField, Range(0.01f, 0.5f)] private float _trailShare = 0.12f;
        [SerializeField, Min(0f)] private float _trailWidth = 0.0019f;
        [SerializeField, Min(0.001f)] private float _planeLength = 0.0135f;

        [Header("Shipping")]
        [SerializeField] private SeaLane[] _lanes = Array.Empty<SeaLane>();
        [SerializeField, Min(0.01f)] private float _shipDegreesPerSecond = 0.28f;
        [SerializeField, Min(1f)] private float _waterLevel = 1.0012f;
        [SerializeField, Range(0.01f, 0.5f)] private float _dockShare = 0.06f;
        [SerializeField, Min(0f)] private float _wakeDegrees = 1.1f;
        [SerializeField, Min(0f)] private float _wakeWidth = 0.0032f;
        [SerializeField, Min(0.001f)] private float _shipLength = 0.0125f;

        [Header("Army")]
        [SerializeField] private ArmyProps _army = new();

        [Header("Models")]
        [SerializeField] private PropModelSet _models = new();
        [SerializeField] private ModelTone _cityTone = new(0.75f, 0.15f, new Color(0.97f, 0.94f, 0.89f), 0.5f, 0.005f);
        [SerializeField] private PropShadow _shadow = new();
        [SerializeField] private ModelTone _vehicleTone = new(0.8f, 0.2f, new Color(0.97f, 0.94f, 0.89f), 0.6f, 0.0012f);

        public Vector2 FadeHeights => _fadeHeights;
        public float Surface => _surface;
        public LabelFootprint Label => _label;
        public float CapitalMargin => _capitalMargin;
        public float VehicleScale => _vehicleScale;
        public float FacilityScale => _facilityScale;
        public float PlaneLength => _planeLength;
        public float ShipLength => _shipLength;
        public PropModelSet Models => _models;
        public ModelTone CityTone => _cityTone;
        public ModelTone VehicleTone => _vehicleTone;
        public PropShadow Shadow => _shadow;
        public CityProfile City => _city;
        public float BillionsPerMillion => _billionsPerMillion;
        public float PlayerGlow => _playerGlow;
        public float OtherGlow => _otherGlow;
        public float WindowShare => _windowShare;
        public float PlayerTint => _playerTint;
        public IReadOnlyList<CountryProps> Countries => _countries;
        public float OilShare => _oilShare;
        public int PumpsPerField => _pumpsPerField;
        public float PumpSpacing => _pumpSpacing;
        public float PumpSeconds => _pumpSeconds;
        public float PumpSwing => _pumpSwing;
        public string GreenTechId => _greenTechId;
        public int Turbines => _turbines;
        public float TurbineSpacing => _turbineSpacing;
        public float RotorDegreesPerSecond => _rotorDegreesPerSecond;
        public float ArmyPerPost => _armyPerPost;
        public Vector2Int Posts => _posts;
        public float PostStep => _postStep;
        public float PostInset => _postInset;
        public float PostNear => _postNear;
        public float RadarDegreesPerSecond => _radarDegreesPerSecond;
        public FlightWeights Weights => _weights;
        public int Planes => _planes;
        public Vector2 DepartureSeconds => _departureSeconds;
        public float FlightDegreesPerSecond => _flightDegreesPerSecond;
        public float FlightLift => _flightLift;
        public Vector2 Cruise => _cruise;
        public float CruisePerDegree => _cruisePerDegree;
        public float AppearShare => _appearShare;
        public int TrailPoints => _trailPoints;
        public float TrailShare => _trailShare;
        public float TrailWidth => _trailWidth;
        public IReadOnlyList<SeaLane> Lanes => _lanes;
        public float ShipDegreesPerSecond => _shipDegreesPerSecond;
        public float WaterLevel => _waterLevel;
        public float DockShare => _dockShare;
        public float WakeDegrees => _wakeDegrees;
        public float WakeWidth => _wakeWidth;
        public ArmyProps Army => _army;

        public CountryProps Find(string countryId)
        {
            foreach (var entry in _countries)
            {
                if (entry != null && entry.CountryId == countryId)
                    return entry;
            }

            return null;
        }

        public float CruiseHeight(Vector2 from, Vector2 to) => Mathf.Clamp(GeoScatter.Distance(from, to) * _cruisePerDegree, _cruise.x, _cruise.y);
    }
}
