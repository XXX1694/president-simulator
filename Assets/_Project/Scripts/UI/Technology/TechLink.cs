using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TechLink : MonoBehaviour
    {
        private const float IdleAlpha = 0.25f;

        [SerializeField] private TechDefinition _from;
        [SerializeField] private Image _line;
        [SerializeField] private FlowLine _flow;

        public void Bind(GameState state, UiPalette palette)
        {
            var lit = TechRules.IsResearched(state, _from);
            var idle = palette.GoldDim;
            var branch = TechScreen.BranchColor(palette, _from.Branch);
            _line.color = lit ? branch : new Color(idle.r, idle.g, idle.b, IdleAlpha);
            if (_flow == null)
                return;

            if (lit)
                _flow.Show(branch);
            else
                _flow.Hide();
        }
    }
}
