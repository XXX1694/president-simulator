using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class PromiseTracker : MonoBehaviour
    {
        [SerializeField] private UiPalette _palette;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private Image _fill;
        [SerializeField] private TMP_Text _effect;

        public void Bind(GameState state, PromiseDefinition promise)
        {
            gameObject.SetActive(promise != null);
            if (promise == null)
                return;

            var kept = PromiseRules.IsKept(state, promise);
            _title.text = promise.Title;
            _fill.fillAmount = PromiseRules.Progress(state, promise);
            _fill.color = kept ? _palette.Positive : _palette.Accent;
            _effect.text = Format.SignedInt(Mathf.RoundToInt(PromiseRules.ElectionEffect(state, promise)));
            _effect.color = kept ? _palette.Positive : _palette.Negative;
        }
    }
}
