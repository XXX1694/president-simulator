using System;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class JournalPanel : MonoBehaviour
    {
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private JournalRow[] _rows = Array.Empty<JournalRow>();
        [SerializeField] private GameObject _empty;

        public void Bind(GameState state)
        {
            var entries = JournalRules.Latest(state, _rows.Length);
            for (var i = 0; i < _rows.Length; i++)
            {
                if (i < entries.Count)
                    _rows[i].Show(GameCalendar.Format(_balance.StartYear, entries[i].Month), entries[i].Text);
                else
                    _rows[i].Hide();
            }

            _empty.SetActive(entries.Count == 0);
        }
    }
}
