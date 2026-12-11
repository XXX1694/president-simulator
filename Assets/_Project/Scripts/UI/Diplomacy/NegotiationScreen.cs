using System;
using PresidentSimulator.Audio;
using PresidentSimulator.Controls;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class NegotiationScreen : MonoBehaviour
    {
        private const float RelationRange = 200f;
        private const float RelationOffset = 100f;
        private const int WarmRelation = 50;
        private const int NeutralRelation = 20;
        private const float DisabledLabelAlpha = 0.4f;
        private const float HarshReaction = 1.4f;
        private const float MildReaction = 0.8f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private ModalWindow _window;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private LeaderPortrait _ours;
        [SerializeField] private Image _ourFlag;
        [SerializeField] private TMP_Text _ourName;
        [SerializeField] private TMP_Text _ourTitle;
        [SerializeField] private LeaderPortrait _theirs;
        [SerializeField] private Image _flag;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _relationValue;
        [SerializeField] private Image _relationFill;
        [SerializeField] private TMP_Text _quote;
        [SerializeField] private Button _aid;
        [SerializeField] private TMP_Text _aidLabel;
        [SerializeField] private Button _trade;
        [SerializeField] private TMP_Text _tradeLabel;
        [SerializeField] private Button _security;
        [SerializeField] private TMP_Text _securityLabel;
        [SerializeField] private Button _pressure;
        [SerializeField] private Button _close;

        private DiplomacyRules _rules;
        private GameState _state;
        private RelationState _relation;
        private LeaderTemperament _temperament;
        private TMP_Text _pressureLabel;
        private string _reaction;
        private string _countryName;

        public event Action Changed;

        public event Action Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public bool IsOpen => _window.IsOpen;

        private DiplomacyRules Rules => _rules ??= new DiplomacyRules(_balance);

        private TMP_Text PressureLabel => _pressureLabel ??= _pressure.GetComponentInChildren<TMP_Text>(true);

        private void Awake()
        {
            _aid.onClick.AddListener(() => Do(DiplomaticAction.Aid));
            _trade.onClick.AddListener(() => Do(DiplomaticAction.Trade));
            _security.onClick.AddListener(() => Do(DiplomaticAction.Security));
            _pressure.onClick.AddListener(() => Do(DiplomaticAction.Pressure));
            _close.onClick.AddListener(Hide);
        }

        public void Show(CountryDefinition player, CountryDefinition country, GameState state)
        {
            _state = state;
            _relation = DiplomacyRules.Find(state, country.Id);
            if (_relation == null)
                return;

            _temperament = country.Temperament;
            _countryName = country.DisplayName;
            _reaction = null;
            _ours.Show(player);
            _ourFlag.sprite = player.Flag;
            _ourName.text = player.LeaderName;
            _ourTitle.text = player.LeaderTitle;
            _theirs.Show(country);
            _flag.sprite = country.Flag;
            _name.text = country.LeaderName;
            _title.text = country.LeaderTitle;
            Refresh();
            _window.Show();
        }

        public void Hide() => _window.Hide();

        public void Press(int index)
        {
            var button = index switch
            {
                0 => _aid,
                1 => _trade,
                2 => _security,
                3 => _pressure,
                _ => null
            };
            UiSubmit.TryPress(button);
        }

        private void Do(DiplomaticAction action)
        {
            if (!Rules.TryDo(_state, _relation, action, _temperament))
                return;

            JournalRules.Add(_state, JournalKind.Diplomacy, JournalTexts.Diplomacy(_countryName, action));
            _reaction = Reaction(action);
            if (action is DiplomaticAction.Trade or DiplomaticAction.Security)
                AudioDirector.Play(SoundId.Treaty);

            Refresh();
            Changed?.Invoke();
        }

        private void Refresh()
        {
            var value = _relation.Value;
            _relationValue.text = Format.SignedInt(value);
            _relationFill.fillAmount = (value + RelationOffset) / RelationRange;
            _relationFill.color = value < 0 ? _palette.Negative : _palette.Positive;
            _quote.text = _reaction ?? Quote(value);

            _aidLabel.text = WithKey($"Помощь: {Format.Money(Rules.AidCost(_state))}, отношения {Format.SignedInt(Rules.AidGain(_temperament))}", ControlAction.Choice1);
            _tradeLabel.text = WithKey(_relation.HasTrade ? "Торговля: подписано" : $"Торговля: от {Format.SignedInt(Rules.TradeRequirement(_temperament))}", ControlAction.Choice2);
            _securityLabel.text = WithKey(_relation.HasSecurity ? "Безопасность: подписано" : $"Безопасность: от {Format.SignedInt(Rules.SecurityRequirement(_temperament))}", ControlAction.Choice3);
            PressureLabel.text = WithKey($"Давление: рейтинг {Format.SignedPoints(_balance.PressureApprovalGain)}, отношения {Format.SignedInt(-Rules.PressureLoss(_temperament))}", ControlAction.Choice4);

            SetAvailable(_aid, _aidLabel, DiplomaticAction.Aid);
            SetAvailable(_trade, _tradeLabel, DiplomaticAction.Trade);
            SetAvailable(_security, _securityLabel, DiplomaticAction.Security);
            _pressure.interactable = Rules.CanDo(_state, _relation, DiplomaticAction.Pressure, _temperament);
        }

        private string WithKey(string text, ControlAction control) => KeyHint.Compose(text, ControlBindings.Display(_input, control));

        private void SetAvailable(Button button, TMP_Text label, DiplomaticAction action)
        {
            var available = Rules.CanDo(_state, _relation, action, _temperament);
            button.interactable = available;
            label.alpha = available ? 1f : DisabledLabelAlpha;
        }

        private string Reaction(DiplomaticAction action) => action switch
        {
            DiplomaticAction.Aid => _temperament.AidGain < 1f ? "«Мы не нуждаемся в подачках.»" : "«Благодарю. Это запомнят.»",
            DiplomaticAction.Pressure when _temperament.PressureLoss > HarshReaction => "«Я этого не забуду.»",
            DiplomaticAction.Pressure when _temperament.PressureLoss < MildReaction => "«Нас это не касается.»",
            DiplomaticAction.Pressure => "«Давайте без угроз.»",
            _ => "«Договорились.»"
        };

        private static string Quote(int relation)
        {
            if (relation >= WarmRelation)
                return "«Рад видеть друга.»";
            if (relation >= NeutralRelation)
                return "«Слушаю вас.»";
            return relation >= 0 ? "«Говорите по делу.»" : "«Нам не о чем говорить.»";
        }
    }
}
