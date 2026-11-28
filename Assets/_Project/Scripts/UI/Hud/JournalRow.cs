using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class JournalRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _date;
        [SerializeField] private TMP_Text _text;

        public void Show(string date, string text)
        {
            _date.text = date;
            _text.text = text;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
