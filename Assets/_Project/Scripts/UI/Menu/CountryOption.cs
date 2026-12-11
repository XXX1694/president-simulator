using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class CountryOption : MonoBehaviour
    {
        private const string GdpPrefix = "ВВП ";

        [SerializeField] private Button _button;
        [SerializeField] private Image _border;
        [SerializeField] private Image _flag;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _economy;

        public Button Button => _button;
        public Image Border => _border;

        public void Bind(CountryDefinition country)
        {
            name = country.DisplayName;
            _flag.sprite = country.Flag;
            _name.text = country.DisplayName;
            _economy.text = GdpPrefix + Format.Money(country.StartGdpBillions);
        }
    }
}
