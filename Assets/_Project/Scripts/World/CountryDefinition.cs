using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using UnityEngine;
using UnityEngine.Video;

namespace PresidentSimulator.World
{
    [CreateAssetMenu(menuName = "President Simulator/Country", fileName = "Country")]
    public sealed class CountryDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private string _capital;
        [SerializeField] private float _populationMillions;
        [SerializeField] private bool _isPlayable;
        [SerializeField] private Sprite _flag;

        [Header("Leader")]
        [SerializeField] private string[] _neighbors = Array.Empty<string>();
        [SerializeField] private Sprite _portrait;
        [SerializeField] private VideoClip _portraitVideo;
        [SerializeField] private string _leaderName;
        [SerializeField] private string _leaderTitle;
        [SerializeField, TextArea] private string _character;
        [SerializeField, TextArea] private string _focus;
        [SerializeField, Range(-100, 100)] private int _initialRelation;
        [SerializeField] private CountryRelation[] _relations = Array.Empty<CountryRelation>();
        [SerializeField, Min(0f)] private float _aidGainMultiplier = 1f;
        [SerializeField, Min(0f)] private float _pressureLossMultiplier = 1f;
        [SerializeField, Range(-50, 50)] private int _tradeOffset;
        [SerializeField, Range(-50, 50)] private int _securityOffset;

        [Header("Start")]
        [SerializeField] private double _startGdpBillions;
        [SerializeField] private double _startTreasuryBillions;
        [SerializeField, Range(0f, 100f)] private float _startApproval;
        [SerializeField, Range(0f, 100f)] private float _startArmy;
        [SerializeField, Range(0f, 0.5f)] private float _startInflation = 0.05f;
        [SerializeField, Range(0f, 0.5f)] private float _startUnemployment = 0.06f;
        [SerializeField, Range(0f, 0.2f)] private float _resourceShare = 0.01f;

        [Header("Map")]
        [SerializeField] private Color _mapColor = Color.gray;
        [SerializeField, Min(0.01f)] private float _labelSize = 0.15f;
        [SerializeField] private Vector2 _labelPosition;
        [SerializeField] private Vector2 _capitalPosition;
        [SerializeField] private GeoPolygon _outline;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string Capital => _capital;
        public float PopulationMillions => _populationMillions;
        public bool IsPlayable => _isPlayable;
        public Sprite Flag => _flag;
        public IReadOnlyList<string> Neighbors => _neighbors;
        public float LabelSize => _labelSize;
        public Sprite Portrait => _portrait;
        public VideoClip PortraitVideo => _portraitVideo;
        public string LeaderName => _leaderName;
        public string LeaderTitle => _leaderTitle;
        public string Character => _character;
        public string Focus => _focus;
        public LeaderTemperament Temperament => new(_aidGainMultiplier, _pressureLossMultiplier, _tradeOffset, _securityOffset);
        public double StartGdpBillions => _startGdpBillions;
        public double StartTreasuryBillions => _startTreasuryBillions;
        public float StartApproval => _startApproval;
        public float StartArmy => _startArmy;
        public float StartInflation => _startInflation;
        public float StartUnemployment => _startUnemployment;
        public float ResourceShare => _resourceShare;
        public Color MapColor => _mapColor;
        public Vector2 LabelPosition => _labelPosition;
        public Vector2 CapitalPosition => _capitalPosition;
        public GeoPolygon Outline => _outline;

        public int RelationTo(string countryId)
        {
            foreach (var relation in _relations)
            {
                if (relation != null && relation.CountryId == countryId)
                    return relation.Value;
            }

            return _initialRelation;
        }
    }
}
