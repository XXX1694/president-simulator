using PresidentSimulator.World;
using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class LeaderCard : MonoBehaviour
    {
        [SerializeField] private LeaderPortrait _portrait;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _title;

        public void Show(CountryDefinition country)
        {
            _portrait.Show(country);
            _name.text = country.LeaderName;
            _title.text = country.LeaderTitle;
        }
    }
}
