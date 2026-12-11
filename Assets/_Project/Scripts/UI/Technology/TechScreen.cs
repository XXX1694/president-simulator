using System;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TechScreen : MonoBehaviour
    {
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private ModalWindow _window;
        [SerializeField] private TMP_Text _economyRate;
        [SerializeField] private TMP_Text _armyRate;
        [SerializeField] private TMP_Text _economyStudied;
        [SerializeField] private TMP_Text _armyStudied;
        [SerializeField] private Image _economyBar;
        [SerializeField] private Image _armyBar;
        [SerializeField] private TechNodeView[] _nodes = Array.Empty<TechNodeView>();
        [SerializeField] private TechLink[] _links = Array.Empty<TechLink>();
        [SerializeField] private Button _close;

        private TechDefinition[] _techs = Array.Empty<TechDefinition>();
        private GameState _state;
        private float _bonusPoints;

        public event Action Changed;

        public event Action Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            _close.onClick.AddListener(Hide);
            _techs = new TechDefinition[_nodes.Length];
            for (var i = 0; i < _nodes.Length; i++)
            {
                _techs[i] = _nodes[i].Tech;
                _nodes[i].Clicked += OnNodeClicked;
            }
        }

        public void Show(GameState state, float bonusPoints)
        {
            _state = state;
            _bonusPoints = bonusPoints;
            _window.Show();
            Refresh();
        }

        public void Hide() => _window.Hide();

        public static Color BranchColor(UiPalette palette, TechBranch branch) => branch == TechBranch.Economy ? palette.Warning : palette.Accent;

        private void OnNodeClicked(TechDefinition tech)
        {
            if (_state == null || !TechRules.TrySelect(_state, tech, _balance))
                return;

            Refresh();
            Changed?.Invoke();
        }

        private void Refresh()
        {
            ShowBranch(TechBranch.Economy, _economyRate, _economyStudied, _economyBar);
            ShowBranch(TechBranch.Army, _armyRate, _armyStudied, _armyBar);
            foreach (var node in _nodes)
                node.Bind(_state, _balance, _bonusPoints, BranchColor(_palette, node.Tech.Branch));
            foreach (var link in _links)
                link.Bind(_state, _palette);
        }

        private void ShowBranch(TechBranch branch, TMP_Text rate, TMP_Text studied, Image bar)
        {
            var progress = TechOutlook.Progress(_state, _techs, branch);
            rate.text = TechTexts.Rate(TechOutlook.MonthlyPoints(_state, branch, _balance, _bonusPoints));
            studied.text = TechTexts.Studied(progress);
            bar.fillAmount = progress.Fraction;
            bar.color = BranchColor(_palette, branch);
        }
    }
}
