using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class GroupRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private TMP_Text _effect;
        [SerializeField] private Image _fill;

        public void Show(string title, string value, float fraction, Color tone, string effect)
        {
            _name.text = title;
            _value.text = value;
            _value.color = tone;
            _fill.color = tone;
            _fill.fillAmount = fraction;
            _effect.text = effect;
            _effect.color = tone;
            _effect.gameObject.SetActive(!string.IsNullOrEmpty(effect));
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
