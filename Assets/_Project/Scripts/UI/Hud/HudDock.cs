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

        public void Open(Component panel)
        {
            foreach (var entry in _entries)
            {
                if (entry.Drawer.gameObject == panel.gameObject)
                    entry.Drawer.Open();
                else
                    entry.Drawer.Close();
            }
        }

        public bool AnyOpen
        {
            get
            {
                foreach (var entry in _entries)
                {
                    if (entry.Drawer.IsOpen)
                        return true;
                }

                return false;
            }
        }

        public void Toggle(Drawer drawer)
        {
            foreach (var entry in _entries)
            {
                if (entry.Drawer == drawer)
                {
                    Toggle(entry);
                    return;
                }
            }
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
