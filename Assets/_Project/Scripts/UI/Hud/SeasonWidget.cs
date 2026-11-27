using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class SeasonWidget : MonoBehaviour
    {
        private const float FullTurn = 360f;

        [SerializeField] private SeasonDefinition[] _seasons = System.Array.Empty<SeasonDefinition>();
        [SerializeField] private Image _art;
        [SerializeField] private Image _previousArt;
        [SerializeField] private Image _yearFill;
        [SerializeField] private RectTransform _ring;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private SeasonParticles _particles;
        [SerializeField, Min(0.01f)] private float _crossfadeSeconds = 0.7f;
        [SerializeField, Min(0.01f)] private float _fillSpeed = 1.2f;
        [SerializeField] private float _turnPerMonth = 30f;
        [SerializeField, Min(0.01f)] private float _turnSpeed = 90f;

        private SeasonDefinition _current;
        private float _fade = 1f;
        private float _fillTarget;
        private float _turn;
        private float _turnTarget;
        private int _month = -1;

        public void Bind(int month, string date)
        {
            _date.text = date;
            var season = Find(SeasonRules.Of(month));
            if (season != null && season != _current)
                Show(season);

            var progress = SeasonRules.YearProgress(month);
            if (_month < 0 || progress < _fillTarget)
                _yearFill.fillAmount = _month < 0 ? progress : 0f;
            if (_month >= 0 && month != _month)
                _turnTarget -= _turnPerMonth;
            _fillTarget = progress;
            _month = month;
        }

        private void Update()
        {
            if (_fade < 1f)
            {
                _fade = Mathf.MoveTowards(_fade, 1f, Time.unscaledDeltaTime / _crossfadeSeconds);
                SetAlpha(_art, Mathf.SmoothStep(0f, 1f, _fade));
                SetAlpha(_previousArt, 1f - Mathf.SmoothStep(0f, 1f, _fade));
            }

            if (!Mathf.Approximately(_yearFill.fillAmount, _fillTarget))
                _yearFill.fillAmount = Mathf.MoveTowards(_yearFill.fillAmount, _fillTarget, Time.unscaledDeltaTime * _fillSpeed);

            if (Mathf.Approximately(_turn, _turnTarget))
                return;

            _turn = Mathf.MoveTowards(_turn, _turnTarget, Time.unscaledDeltaTime * _turnSpeed);
            _ring.localRotation = Quaternion.Euler(0f, 0f, _turn % FullTurn);
        }

        private void Show(SeasonDefinition season)
        {
            var first = _current == null;
            _previousArt.sprite = first ? season.Art : _current.Art;
            _art.sprite = season.Art;
            _current = season;
            _title.text = season.Title;
            _fade = first ? 1f : 0f;
            SetAlpha(_art, first ? 1f : 0f);
            SetAlpha(_previousArt, first ? 0f : 1f);
            _particles.Play(season);
        }

        private SeasonDefinition Find(Season season)
        {
            foreach (var item in _seasons)
            {
                if (item.Season == season)
                    return item;
            }

            return null;
        }

        private static void SetAlpha(Graphic graphic, float alpha)
        {
            var color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }
}
