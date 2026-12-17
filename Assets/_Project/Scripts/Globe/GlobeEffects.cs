using System;
using System.Collections.Generic;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeEffects : MonoBehaviour
    {
        private const float MinFlashFade = 0.01f;
        private const float MinAlarm = 0.001f;

        [SerializeField] private GlobeView _globe;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private GlobeArc _arcTemplate;
        [SerializeField] private GlobeOverlay _overlay;
        [SerializeField] private GlobeFireworks _fireworks;

        [Header("Arcs")]
        [SerializeField, Min(2)] private int _arcPoints = 64;
        [SerializeField, Min(0f)] private float _arcLift = 0.006f;
        [SerializeField, Min(0f)] private float _heightPerRadian = 0.12f;
        [SerializeField] private Vector2 _heightRange = new(0.012f, 0.055f);
        [SerializeField, Min(0f)] private float _securityExtraHeight = 0.008f;
        [SerializeField, Min(0f)] private float _actionWidth = 0.01f;
        [SerializeField, Min(0f)] private float _treatyWidth = 0.005f;
        [SerializeField, Range(0f, 1f)] private float _treatyOpacity = 0.7f;
        [SerializeField, Min(0f)] private float _treatyFlow = 0.15f;

        [Header("Waves")]
        [SerializeField, Min(0.01f)] private float _waveSeconds = 2.6f;
        [SerializeField, Min(0f)] private float _waveReach = 22f;
        [SerializeField, Min(0f)] private float _waveWidth = 1.8f;
        [SerializeField, Range(0f, 1f)] private float _waveOpacity = 0.5f;
        [SerializeField, Min(0.01f)] private float _defeatSeconds = 4.5f;
        [SerializeField, Range(0f, 1f)] private float _defeatOpacity = 0.6f;
        [SerializeField, Min(0f)] private float _defeatWidth = 3f;
        [SerializeField, Range(0f, 1f)] private float _rippleOpacity = 0.8f;

        [Header("Borders")]
        [SerializeField, Min(0.01f)] private float _flashRise = 0.15f;
        [SerializeField, Min(0.01f)] private float _flashSeconds = 1.5f;
        [SerializeField, Min(0.01f)] private float _alarmPeriod = 2.8f;
        [SerializeField, Range(0f, 1f)] private float _alarmStrength = 0.6f;
        [SerializeField, Range(0f, 1f)] private float _stillAlarm = 0.4f;
        [SerializeField, Min(0f)] private float _stillSeconds = 2f;
        [SerializeField, Min(0f)] private float _victorySeconds = 6f;

        [Header("Queue")]
        [SerializeField, Min(0f)] private float _releaseDelay = 0.3f;
        [SerializeField, Min(1)] private int _maxQueued = 12;

        private readonly GlobeCueTracker _tracker = new();
        private readonly List<GlobeCue> _cues = new();
        private readonly Queue<GlobeCue> _queue = new();
        private readonly List<GlobeArc> _pool = new();
        private readonly List<GlobeArc> _treaties = new();
        private readonly List<GlobeArc> _actions = new();
        private readonly Predicate<GlobeArc> _isFinished = arc => !arc.Playing;
        private GameState _state;
        private float[] _flashAt;
        private float[] _flashUntil;
        private Color[] _flashColors;
        private bool[] _flashLit;
        private bool[] _alarmLit;
        private bool _treatiesVisible = true;
        private float _zoomScale = 1f;
        private int _queuedFrame;
        private float _clearSince;
        private bool _wasReduced;

        public event Action<GameState> Observed;

        public bool Held { get; set; }

        private static bool Reduced => MotionPreference.Reduced;

        private void Awake()
        {
            _arcTemplate.gameObject.SetActive(false);
            var count = _globe.Countries.Count;
            _flashAt = new float[count];
            _flashUntil = new float[count];
            _flashColors = new Color[count];
            _flashLit = new bool[count];
            _alarmLit = new bool[count];
        }

        private void LateUpdate()
        {
            var now = Time.unscaledTime;
            if (Held)
                _clearSince = now;
            else if (_queue.Count > 0 && Time.frameCount > _queuedFrame && now - _clearSince >= _releaseDelay)
                Play(_queue.Dequeue());

            if (_wasReduced != Reduced)
                ApplyMotionPreference();

            ReleaseFinishedArcs();
            UpdateBorders(now);
        }

        public void Observe(GameState state, BalanceConfig config)
        {
            if (!ReferenceEquals(state, _state))
                Restart();

            _state = state;
            _tracker.Observe(state, config, _cues);
            foreach (var cue in _cues)
            {
                if (cue.WaitsForMap)
                    Enqueue(cue);
                else
                    Play(cue);
            }

            _queuedFrame = Time.frameCount;
            ApplyMotionPreference();
            Observed?.Invoke(state);
        }

        public void SetTreatiesVisible(bool visible)
        {
            _treatiesVisible = visible;
            RefreshTreaties();
        }

        public void SetZoomScale(float scale)
        {
            _zoomScale = scale;
            foreach (var arc in _pool)
                arc.SetZoomScale(scale);
        }

        private void ApplyMotionPreference()
        {
            _wasReduced = Reduced;
            if (Reduced)
                _fireworks.Stop();

            var player = _state != null ? Find(_state.CountryId) : null;
            if (player != null)
                _overlay.SetRipple(_tracker.EventPending, Capital(player), _palette.Warning * new Color(1f, 1f, 1f, _rippleOpacity), Reduced);
            RefreshTreaties();
        }

        private void Restart()
        {
            _queue.Clear();
            _fireworks.Stop();
            for (var i = 0; i < _flashUntil.Length; i++)
                _flashUntil[i] = 0f;
            foreach (var arc in _pool)
                arc.Release();
            _treaties.Clear();
            _actions.Clear();
        }

        private void Enqueue(GlobeCue cue)
        {
            if (_queue.Count >= _maxQueued)
                _queue.Dequeue();
            _queue.Enqueue(cue);
        }

        private void Play(GlobeCue cue)
        {
            var country = Find(cue.CountryId);
            if (country == null)
                return;

            if (cue.IsArc)
                PlayArc(cue, country);
            else if (cue.Kind == GlobeCueKind.RelationShift)
                Flash(country, Opaque(country.Tone), 0f, Reduced ? _stillSeconds : _flashSeconds);
            else if (cue.Kind == GlobeCueKind.MonthWave && !Reduced)
                _overlay.PlayWave(Capital(country), _palette.Accent * new Color(1f, 1f, 1f, _waveOpacity), _waveSeconds, _waveReach, _waveWidth);
            else if (cue.Kind == GlobeCueKind.Victory)
                Celebrate(country);
            else if (cue.Kind == GlobeCueKind.Defeat && !Reduced)
                _overlay.PlayWave(Capital(country), _palette.TextDim * new Color(1f, 1f, 1f, _defeatOpacity), _defeatSeconds, _waveReach, _defeatWidth);
        }

        private void Celebrate(GlobeCountry country)
        {
            if (Reduced)
            {
                Flash(country, Opaque(_palette.Positive), 0f, _victorySeconds);
                return;
            }

            _fireworks.Play(Capital(country));
        }

        private void PlayArc(GlobeCue cue, GlobeCountry partner)
        {
            var player = Find(_state.CountryId);
            if (player == null)
                return;

            var arc = Draw(player, partner, cue.Kind, _actionWidth);
            arc.Play(cue.Kind, cue.CountryId, ArcColor(cue.Kind), Reduced);
            _actions.Add(arc);
            Flash(partner, Opaque(partner.Tone), Reduced ? 0f : arc.TravelSeconds, Reduced ? _stillSeconds : _flashSeconds);
            RefreshTreaties();
        }

        private void RefreshTreaties()
        {
            foreach (var arc in _treaties)
                arc.Release();
            _treaties.Clear();
            if (_state == null || !_treatiesVisible)
                return;

            var player = Find(_state.CountryId);
            if (player == null)
                return;

            foreach (var relation in _state.Relations)
            {
                var partner = Find(relation.CountryId);
                if (partner == null)
                    continue;

                if (relation.HasTrade && !IsAnnounced(relation.CountryId, GlobeCueKind.Trade))
                    HoldTreaty(player, partner, GlobeCueKind.Trade);
                if (relation.HasSecurity && !IsAnnounced(relation.CountryId, GlobeCueKind.Security))
                    HoldTreaty(player, partner, GlobeCueKind.Security);
            }
        }

        private void HoldTreaty(GlobeCountry player, GlobeCountry partner, GlobeCueKind kind)
        {
            var arc = Draw(player, partner, kind, _treatyWidth);
            arc.Hold(kind, partner.Country.Id, ArcColor(kind), _treatyOpacity, Reduced ? 0f : _treatyFlow);
            _treaties.Add(arc);
        }

        private bool IsAnnounced(string countryId, GlobeCueKind kind)
        {
            foreach (var cue in _queue)
            {
                if (cue.Kind == kind && cue.CountryId == countryId)
                    return true;
            }

            foreach (var arc in _actions)
            {
                if (arc.Playing && arc.Kind == kind && arc.CountryId == countryId)
                    return true;
            }

            return false;
        }

        private GlobeArc Draw(GlobeCountry from, GlobeCountry to, GlobeCueKind kind, float width)
        {
            var start = from.Country.CapitalPosition;
            var end = to.Country.CapitalPosition;
            var height = GlobeMath.ArcHeight(start, end, _heightPerRadian, _heightRange) + (kind == GlobeCueKind.Security ? _securityExtraHeight : 0f);
            var arc = Rent();
            arc.SetZoomScale(_zoomScale);
            arc.Draw(start, end, _arcLift, height, _arcPoints, width);
            return arc;
        }

        private GlobeArc Rent()
        {
            foreach (var arc in _pool)
            {
                if (!arc.gameObject.activeSelf)
                    return arc;
            }

            var created = Instantiate(_arcTemplate, _arcTemplate.transform.parent, false);
            _pool.Add(created);
            return created;
        }

        private void ReleaseFinishedArcs()
        {
            var finished = _actions.RemoveAll(_isFinished);
            if (finished > 0)
                RefreshTreaties();
        }

        private void Flash(GlobeCountry country, Color color, float delay, float seconds)
        {
            var index = IndexOf(country);
            if (index < 0)
                return;

            _flashAt[index] = Time.unscaledTime + delay;
            _flashUntil[index] = _flashAt[index] + seconds;
            _flashColors[index] = color;
        }

        private void UpdateBorders(float now)
        {
            var countries = _globe.Countries;
            for (var i = 0; i < countries.Count; i++)
            {
                var country = countries[i];
                var flash = FlashAmount(i, now);
                if (flash > 0f || _flashLit[i])
                    country.SetBorderFlash(_flashColors[i], flash);
                _flashLit[i] = flash > 0f;

                var alarm = _state != null && _tracker.Danger && country.Country.Id == _state.CountryId ? AlarmAmount(now) : 0f;
                if (alarm > 0f || _alarmLit[i])
                    country.SetBorderAlarm(_palette.Negative, alarm);
                _alarmLit[i] = alarm > 0f;
            }
        }

        private float FlashAmount(int index, float now)
        {
            if (now < _flashAt[index] || now >= _flashUntil[index])
                return 0f;

            if (Reduced)
                return 1f;

            var elapsed = now - _flashAt[index];
            if (elapsed < _flashRise)
                return elapsed / _flashRise;

            var decay = 1f - (elapsed - _flashRise) / Mathf.Max(_flashUntil[index] - _flashAt[index] - _flashRise, MinFlashFade);
            return decay * decay;
        }

        private float AlarmAmount(float now)
        {
            if (Reduced)
                return _stillAlarm;

            var wave = (1f - Mathf.Cos(now / _alarmPeriod * Mathf.PI * 2f)) / 2f;
            return Mathf.Max(MinAlarm, wave * _alarmStrength);
        }

        private Color ArcColor(GlobeCueKind kind) => kind switch
        {
            GlobeCueKind.Pressure => _palette.Negative,
            GlobeCueKind.Security => _palette.Accent,
            _ => _palette.Positive
        };

        private GlobeCountry Find(string countryId)
        {
            foreach (var country in _globe.Countries)
            {
                if (country.Country != null && country.Country.Id == countryId)
                    return country;
            }

            return null;
        }

        private int IndexOf(GlobeCountry country)
        {
            var countries = _globe.Countries;
            for (var i = 0; i < countries.Count; i++)
            {
                if (countries[i] == country)
                    return i;
            }

            return -1;
        }

        private static Vector3 Capital(GlobeCountry country) => GlobeMath.ToSphere(country.Country.CapitalPosition, 1f);

        private static Color Opaque(Color color) => new(color.r, color.g, color.b, 1f);
    }
}
