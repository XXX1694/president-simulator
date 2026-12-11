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

        public void Bind(GameState state, UiPalette palette)
        {
            var lit = TechRules.IsResearched(state, _from);
            var idle = palette.GoldDim;
            _line.color = lit ? TechScreen.BranchColor(palette, _from.Branch) : new Color(idle.r, idle.g, idle.b, IdleAlpha);
        }
    }
}
