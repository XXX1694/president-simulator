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
        [SerializeField] private ModalWindow _window;
        [SerializeField] private TMP_Text _economyRate;
        [SerializeField] private TMP_Text _armyRate;
        [SerializeField] private TechNodeView[] _nodes = Array.Empty<TechNodeView>();
        [SerializeField] private Button _close;

        private GameState _state;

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
            foreach (var node in _nodes)
                node.Clicked += OnNodeClicked;
        }

        public void Show(GameState state)
        {
            _state = state;
            _window.Show();
            Refresh();
        }

        public void Hide() => _window.Hide();

        private void OnNodeClicked(TechDefinition tech)
        {
            if (_state == null || !TechRules.TrySelect(_state, tech))
                return;

            Refresh();
            Changed?.Invoke();
        }

        private void Refresh()
        {
            _economyRate.text = Rate(TechBranch.Economy);
            _armyRate.text = Rate(TechBranch.Army);
            foreach (var node in _nodes)
                node.Bind(_state);
        }

        private string Rate(TechBranch branch)
        {
            return "+" + Format.Decimal(TechRules.MonthlyPoints(_state.Policy, branch, _balance)) + " в месяц";
        }
    }
}
