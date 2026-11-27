using PresidentSimulator.Audio;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class HudDock : MonoBehaviour
    {
        [SerializeField] private DockEntry[] _entries = System.Array.Empty<DockEntry>();

        private void Awake()
        {
            foreach (var entry in _entries)
            {
                var current = entry;
                current.Button.onClick.AddListener(() => Toggle(current));
                current.Drawer.Changed += () => current.Icon.SetSelected(current.Drawer.IsOpen);
            }
        }

        private void Start()
        {
            foreach (var entry in _entries)
                entry.Icon.SetSelected(entry.Drawer.IsOpen);
        }

        public void CloseAll()
        {
            foreach (var entry in _entries)
                entry.Drawer.Close();
        }

        private void Toggle(DockEntry chosen)
        {
            var opening = !chosen.Drawer.IsOpen;
            foreach (var entry in _entries)
            {
                if (entry != chosen)
                    entry.Drawer.Close();
            }

            chosen.Drawer.Toggle();
            AudioDirector.Play(opening ? SoundId.Select : SoundId.Back);
        }
    }
}
