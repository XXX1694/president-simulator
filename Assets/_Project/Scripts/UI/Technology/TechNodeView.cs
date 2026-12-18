using System;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TechNodeView : MonoBehaviour
    {
        private const float LockedAlpha = 0.5f;
        private const float ResearchedTint = 0.16f;
        private const float ActiveTint = 0.08f;
        private const float IdleIconBack = 0.08f;
        private const float ActiveIconBack = 0.22f;
        private const float PausedFill = 0.5f;
        private const float IdleBorder = 0.55f;
        private const float AvailableGlow = 0.16f;

        [SerializeField] private TechDefinition _tech;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private Button _button;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _background;
        [SerializeField] private Image _border;
        [SerializeField] private Image _iconBack;
        [SerializeField] private Image _icon;
        [SerializeField] private Image _badge;
        [SerializeField] private Image _badgeIcon;
        [SerializeField] private Sprite _check;
        [SerializeField] private Sprite _lock;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _effects;
        [SerializeField] private TMP_Text _status;
        [SerializeField] private GameObject _track;
        [SerializeField] private Image _progress;
        [SerializeField] private GlowPulse _glow;
        [SerializeField] private Flash _flash;

        private TechNodeState? _shown;

        public event Action<TechDefinition> Clicked;

        public TechDefinition Tech => _tech;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke(_tech));

        public void Bind(GameState state, BalanceConfig config, float bonusPoints, Color branch)
        {
            var nodeState = TechOutlook.State(state, _tech);
            _button.interactable = TechRules.CanSelect(state, _tech, config);
            Animate(nodeState, branch);
            _group.alpha = nodeState == TechNodeState.Locked ? LockedAlpha : 1f;
            _title.text = _tech.Title;
            _icon.sprite = _tech.Icon;
            _effects.text = TechTexts.Effects(_tech);
            _effects.color = _palette.TextDim;
            _progress.fillAmount = TechOutlook.Fraction(state, _tech);
            _track.SetActive(nodeState is TechNodeState.Active or TechNodeState.Paused);

            switch (nodeState)
            {
                case TechNodeState.Researched:
                    Paint(Tint(branch, ResearchedTint), branch, branch, _palette.Background, _palette.Text);
                    ShowBadge(_check, branch);
                    _status.text = TechTexts.Researched;
                    _status.color = branch;
                    break;
                case TechNodeState.Active:
                    Paint(Tint(branch, ActiveTint), branch, Tint(branch, ActiveIconBack), branch, _palette.Text);
                    HideBadge();
                    _progress.color = branch;
                    _status.text = TechTexts.Join(TechTexts.Points(TechRules.Points(state, _tech), _tech.Cost), TechTexts.MonthsLeft(TechOutlook.MonthsLeft(state, _tech, config, bonusPoints)));
                    break;
                case TechNodeState.Paused:
                    Paint(_palette.PanelLight, Tint(branch, IdleBorder), Tint(_palette.Text, IdleIconBack), _palette.Text, _palette.TextDim);
                    HideBadge();
                    _progress.color = Tint(branch, PausedFill);
                    _status.text = TechTexts.Join(TechTexts.Points(TechRules.Points(state, _tech), _tech.Cost), TechTexts.Paused);
                    break;
                case TechNodeState.Available:
                    Paint(_palette.PanelLight, Tint(_palette.GoldDim, IdleBorder), Tint(_palette.Text, IdleIconBack), _palette.Text, _palette.Text);
                    HideBadge();
                    _status.text = Price(state, config);
                    break;
                default:
                    Paint(_palette.PanelLight, Tint(_palette.GoldDim, IdleBorder), Tint(_palette.Text, IdleIconBack), _palette.TextDim, _palette.TextDim);
                    ShowBadge(_lock, _palette.GoldDim);
                    _status.text = TechTexts.Requires(_tech);
                    break;
            }
        }

        private void Animate(TechNodeState nodeState, Color branch)
        {
            var changed = _shown.HasValue && _shown.Value != nodeState;
            _shown = nodeState;
            if (changed && nodeState is (TechNodeState.Researched or TechNodeState.Active) && _flash != null)
                _flash.Play(branch);
            if (_glow == null)
                return;

            if (nodeState == TechNodeState.Active)
                _glow.Show(branch);
            else if (nodeState == TechNodeState.Available && _button.interactable)
                _glow.Show(branch, AvailableGlow);
            else
                _glow.Hide();
        }

        private void Paint(Color background, Color border, Color iconBack, Color icon, Color status)
        {
            _background.color = background;
            _border.color = border;
            _iconBack.color = iconBack;
            _icon.color = icon;
            _title.color = _palette.Text;
            _status.color = status;
        }

        private void ShowBadge(Sprite sprite, Color color)
        {
            _badge.gameObject.SetActive(true);
            _badge.color = color;
            _badgeIcon.sprite = sprite;
            _badgeIcon.color = _palette.Background;
        }

        private void HideBadge() => _badge.gameObject.SetActive(false);

        private string Price(GameState state, BalanceConfig config)
        {
            var cost = TechRules.Cost(state, _tech, config);
            var text = "казна " + Format.SignedMoney(-cost);
            return state.Treasury >= cost ? text : $"<color=#{ColorUtility.ToHtmlStringRGB(_palette.Negative)}>{text}</color>";
        }

        private static Color Tint(Color color, float alpha) => new(color.r, color.g, color.b, alpha);
    }
}
