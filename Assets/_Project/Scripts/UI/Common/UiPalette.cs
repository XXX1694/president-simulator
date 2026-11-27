using UnityEngine;

namespace PresidentSimulator.UI
{
    [CreateAssetMenu(menuName = "President Simulator/UI Palette", fileName = "UiPalette")]
    public sealed class UiPalette : ScriptableObject
    {
        [Header("Base")]
        [SerializeField] private Color _background = new(0.059f, 0.106f, 0.086f);
        [SerializeField] private Color _panel = new(0.071f, 0.129f, 0.106f, 0.94f);
        [SerializeField] private Color _panelLight = new(0.122f, 0.212f, 0.176f);
        [SerializeField] private Color _gold = new(0.788f, 0.643f, 0.38f);
        [SerializeField] private Color _goldBright = new(0.894f, 0.773f, 0.553f);
        [SerializeField] private Color _goldDim = new(0.553f, 0.459f, 0.282f);
        [SerializeField] private Color _accent = new(0.184f, 0.702f, 0.776f);
        [SerializeField] private Color _text = new(0.929f, 0.902f, 0.839f);
        [SerializeField] private Color _textDim = new(0.663f, 0.69f, 0.639f);
        [SerializeField] private Color _positive = new(0.525f, 0.753f, 0.541f);
        [SerializeField] private Color _negative = new(0.878f, 0.416f, 0.373f);
        [SerializeField] private Color _warning = new(0.89f, 0.698f, 0.353f);

        [Header("Map")]
        [SerializeField] private Color _land = new(0.102f, 0.141f, 0.204f);
        [SerializeField] private Color _water = new(0.043f, 0.11f, 0.18f);
        [SerializeField] private Color _coast = new(0.494f, 0.627f, 0.769f, 0.45f);
        [SerializeField] private Color _grid = new(0.831f, 0.686f, 0.216f, 0.07f);
        [SerializeField] private Color _border = new(0.039f, 0.067f, 0.106f);
        [SerializeField] private Color _selection = new(0.97f, 0.89f, 0.63f);
        [SerializeField, Range(0f, 1f)] private float _hoverTint = 0.16f;
        [SerializeField, Range(0f, 1f)] private float _selectedTint = 0.28f;

        public Color Background => _background;
        public Color Panel => _panel;
        public Color PanelLight => _panelLight;
        public Color Gold => _gold;
        public Color GoldBright => _goldBright;
        public Color GoldDim => _goldDim;
        public Color Accent => _accent;
        public Color Text => _text;
        public Color TextDim => _textDim;
        public Color Positive => _positive;
        public Color Negative => _negative;
        public Color Warning => _warning;
        public Color Land => _land;
        public Color Water => _water;
        public Color Coast => _coast;
        public Color Grid => _grid;
        public Color Border => _border;
        public Color Selection => _selection;
        public float HoverTint => _hoverTint;
        public float SelectedTint => _selectedTint;

        public Color Tone(float value, Color neutral) => value > 0f ? _positive : value < 0f ? _negative : neutral;
    }
}
