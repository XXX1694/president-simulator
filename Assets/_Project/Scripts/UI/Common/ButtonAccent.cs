using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ButtonAccent : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private Graphic _accent;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private Graphic _icon;
        [SerializeField] private Color _labelNormal = Color.white;
        [SerializeField] private Color _labelActive = Color.yellow;
        [SerializeField] private Color _iconNormal = Color.gray;
        [SerializeField] private Color _iconActive = Color.yellow;

        private bool _hovered;
        private bool _selected;

        private void OnEnable() => Refresh();

        public void OnPointerEnter(PointerEventData eventData) => Set(ref _hovered, true);

        public void OnPointerExit(PointerEventData eventData) => Set(ref _hovered, false);

        public void OnSelect(BaseEventData eventData) => Set(ref _selected, true);

        public void OnDeselect(BaseEventData eventData) => Set(ref _selected, false);

        private void Set(ref bool field, bool value)
        {
            field = value;
            Refresh();
        }

        private void Refresh()
        {
            var active = _hovered || _selected;
            if (_accent != null)
                _accent.enabled = active;
            if (_label != null)
                _label.color = active ? _labelActive : _labelNormal;
            if (_icon != null)
                _icon.color = active ? _iconActive : _iconNormal;
        }
    }
}
