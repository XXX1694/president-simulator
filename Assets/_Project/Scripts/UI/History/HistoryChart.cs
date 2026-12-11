using System;
using System.Collections.Generic;
using PresidentSimulator.Reports;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PresidentSimulator.UI
{
    public sealed class HistoryChart : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
    {
        private const int SmoothSteps = 8;
        private const float EdgeShare = 0.12f;
        private const float HighShare = 0.78f;
        private const float TooltipGap = 16f;
        private const float EaseCube = 3f;
        private const float Center = 0.5f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private RectTransform _plot;
        [SerializeField] private LineChartGraphic _line;
        [SerializeField] private ChartMark[] _grid = Array.Empty<ChartMark>();
        [SerializeField] private ChartMark[] _years = Array.Empty<ChartMark>();
        [SerializeField] private ChartMark[] _thresholds = Array.Empty<ChartMark>();
        [SerializeField] private ChartMark _zero;
        [SerializeField] private ChartMark _election;
        [SerializeField] private RectTransform _latest;
        [SerializeField] private RectTransform _guide;
        [SerializeField] private RectTransform _dot;
        [SerializeField] private RectTransform _tooltip;
        [SerializeField] private TMP_Text _tooltipText;
        [SerializeField] private GameObject _empty;
        [SerializeField, Range(0f, 1f)] private float _gridAlpha = 0.12f;
        [SerializeField, Range(0f, 1f)] private float _zeroAlpha = 0.55f;
        [SerializeField, Min(0.01f)] private float _revealSeconds = 0.6f;

        private HistorySeries _series;
        private int _startYear;
        private float _reveal = 1f;
        private bool _hovered;

        private void Update()
        {
            if (_reveal >= 1f)
                return;

            _reveal = MotionPreference.Reduced ? 1f : Mathf.MoveTowards(_reveal, 1f, Time.unscaledDeltaTime / _revealSeconds);
            ApplyReveal();
        }

        public void Show(HistorySeries series, int startYear, bool animate)
        {
            _series = series;
            _startYear = startYear;
            ShowGrid(series);
            ShowYears(series);
            ShowThresholds(series);
            ShowLine(series);
            _empty.SetActive(series.IsEmpty);
            _reveal = animate && !MotionPreference.Reduced ? 0f : 1f;
            ApplyReveal();
            HideHover();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            Track(eventData);
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            if (_hovered)
                Track(eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            HideHover();
        }

        private void ShowGrid(HistorySeries series)
        {
            var scale = series.Scale;
            var line = Fade(_palette.TextDim, _gridAlpha);
            for (var i = 0; i < _grid.Length; i++)
            {
                if (i < scale.TickCount)
                    _grid[i].Show(series.Y(scale.Tick(i)), HistoryTexts.Axis(series.Metric, scale.Tick(i)), line, _palette.TextDim);
                else
                    _grid[i].Hide();
            }

            var zeroVisible = series.MarksZero && scale.Min < 0f && scale.Max > 0f;
            if (zeroVisible)
                _zero.Show(series.Y(0f), string.Empty, Fade(_palette.Text, _zeroAlpha), _palette.Text);
            else
                _zero.Hide();
        }

        private void ShowYears(HistorySeries series)
        {
            var marks = HistoryRules.YearMarks(series.Months);
            var line = Fade(_palette.TextDim, _gridAlpha);
            for (var i = 0; i < _years.Length; i++)
            {
                if (i < marks.Count && marks[i] < series.Months)
                    _years[i].Show(series.X(marks[i]), GameCalendar.Year(_startYear, marks[i]).ToString(), line, _palette.TextDim);
                else
                    _years[i].Hide();
            }

            _election.Show(series.X(series.Months), HistoryTexts.Election, Fade(_palette.Text, _zeroAlpha), _palette.Text);
        }

        private void ShowThresholds(HistorySeries series)
        {
            for (var i = 0; i < _thresholds.Length; i++)
            {
                if (i >= series.Thresholds.Count)
                {
                    _thresholds[i].Hide();
                    continue;
                }

                var threshold = series.Thresholds[i];
                var tone = threshold.Level == IndicatorLevel.Danger ? _palette.Negative : _palette.Warning;
                var text = HistoryTexts.Threshold(threshold.Kind, HistoryTexts.Axis(series.Metric, threshold.Value));
                _thresholds[i].Show(series.Y(threshold.Value), text, tone, tone);
            }
        }

        private void ShowLine(HistorySeries series)
        {
            var points = new List<Vector2>(series.Points.Count);
            foreach (var point in series.Points)
                points.Add(Position(series, point));

            var baseline = series.MarksZero ? Mathf.Clamp01(series.Y(0f)) : 0f;
            _line.color = _palette.Accent;
            _line.SetPoints(ChartCurve.Smooth(points, SmoothSteps), baseline);
            if (points.Count > 0)
                Place(_latest, points[^1]);
        }

        private void ApplyReveal()
        {
            var eased = 1f - Mathf.Pow(1f - _reveal, EaseCube);
            _line.Reveal = eased;
            _latest.gameObject.SetActive(_series != null && !_series.IsEmpty && _reveal >= 1f);
        }

        private void Track(PointerEventData eventData)
        {
            if (_series == null || _series.IsEmpty || !RectTransformUtility.ScreenPointToLocalPointInRectangle(_plot, eventData.position, eventData.enterEventCamera, out var local))
            {
                HideHover();
                return;
            }

            var rect = _plot.rect;
            var x = (local.x - rect.xMin) / rect.width;
            var index = HistoryRules.Nearest(_series.Points, _series.MonthAt(x));
            if (index < 0)
            {
                HideHover();
                return;
            }

            var point = _series.Points[index];
            var position = Position(_series, point);
            ShowHover(position, HistoryTexts.Point(GameCalendar.Format(_startYear, point.Month), HistoryTexts.Value(_series.Metric, point.Value)));
        }

        private void ShowHover(Vector2 position, string text)
        {
            _guide.gameObject.SetActive(true);
            _guide.anchorMin = new Vector2(position.x, 0f);
            _guide.anchorMax = new Vector2(position.x, 1f);
            _guide.anchoredPosition = Vector2.zero;
            _dot.gameObject.SetActive(true);
            Place(_dot, position);
            _tooltip.gameObject.SetActive(true);
            _tooltipText.text = text;
            var high = position.y > HighShare;
            var pivotX = position.x < EdgeShare ? 0f : position.x > 1f - EdgeShare ? 1f : Center;
            _tooltip.pivot = new Vector2(pivotX, high ? 1f : 0f);
            Place(_tooltip, position);
            _tooltip.anchoredPosition = new Vector2(0f, high ? -TooltipGap : TooltipGap);
        }

        private void HideHover()
        {
            _guide.gameObject.SetActive(false);
            _dot.gameObject.SetActive(false);
            _tooltip.gameObject.SetActive(false);
        }

        private static Vector2 Position(HistorySeries series, HistoryPoint point) => new(series.X(point.Month), series.Y(point.Value));

        private static void Place(RectTransform target, Vector2 position)
        {
            target.anchorMin = position;
            target.anchorMax = position;
            target.anchoredPosition = Vector2.zero;
        }

        private static Color Fade(Color color, float alpha)
        {
            color.a = alpha;
            return color;
        }
    }
}
