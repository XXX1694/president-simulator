using System;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TechScreen : MonoBehaviour
    {
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private ModalWindow _window;
        [SerializeField] private TechBranchView[] _branches = Array.Empty<TechBranchView>();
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

        public static Color BranchColor(UiPalette palette, TechBranch branch) => branch switch
        {
            TechBranch.Economy => palette.Warning,
            TechBranch.Society => palette.Positive,
            _ => palette.Accent,
        };

        private void OnNodeClicked(TechDefinition tech)
        {
            if (_state == null || !TechRules.TrySelect(_state, tech, _balance))
                return;

            Refresh();
            Changed?.Invoke();
        }

        private void Refresh()
        {
            foreach (var branch in _branches)
                branch.Bind(TechOutlook.Progress(_state, _techs, branch.Branch), TechOutlook.MonthlyPoints(_state, branch.Branch, _balance, _bonusPoints), BranchColor(_palette, branch.Branch));
            foreach (var node in _nodes)
                node.Bind(_state, _balance, _bonusPoints, BranchColor(_palette, node.Tech.Branch));
            foreach (var link in _links)
                link.Bind(_state, _palette);
        }
    }
}
