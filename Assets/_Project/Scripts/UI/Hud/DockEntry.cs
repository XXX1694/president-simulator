using System;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    [Serializable]
    public sealed class DockEntry
    {
        [SerializeField] private Button _button;
        [SerializeField] private HudIcon _icon;
        [SerializeField] private Drawer _drawer;

        public Button Button => _button;
        public HudIcon Icon => _icon;
        public Drawer Drawer => _drawer;
    }
}
