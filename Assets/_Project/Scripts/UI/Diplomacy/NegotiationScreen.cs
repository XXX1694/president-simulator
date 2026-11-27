using System;
using PresidentSimulator.Audio;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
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

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private ModalWindow _window;
        [SerializeField] private Image _portrait;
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

        public event Action Changed;

        public event Action Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public bool IsOpen => _window.IsOpen;

        private DiplomacyRules Rules => _rules ??= new DiplomacyRules(_balance);

        private void Awake()
        {
            _aid.onClick.AddListener(() => Do(DiplomaticAction.Aid));
            _trade.onClick.AddListener(() => Do(DiplomaticAction.Trade));
            _security.onClick.AddListener(() => Do(DiplomaticAction.Security));
            _pressure.onClick.AddListener(() => Do(DiplomaticAction.Pressure));
            _close.onClick.AddListener(Hide);
        }

        public void Show(CountryDefinition country, GameState state)
        {
            _state = state;
            _relation = DiplomacyRules.Find(state, country.Id);
            if (_relation == null)
                return;

            _portrait.sprite = country.Portrait;
            _flag.sprite = country.Flag;
            _name.text = country.LeaderName;
            _title.text = country.LeaderTitle;
            Refresh();
            _window.Show();
        }

        public void Hide() => _window.Hide();

        private void Do(DiplomaticAction action)
        {
            if (!Rules.TryDo(_state, _relation, action))
                return;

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
            _quote.text = Quote(value);

            _aidLabel.text = $"Помощь: {Format.Money(Rules.AidCost(_state))}";
            _tradeLabel.text = _relation.HasTrade ? "Торговля: подписано" : $"Торговля: от {Format.SignedInt(_balance.TradeRelationRequired)}";
            _securityLabel.text = _relation.HasSecurity ? "Безопасность: подписано" : $"Безопасность: от {Format.SignedInt(_balance.SecurityRelationRequired)}";

            SetAvailable(_aid, _aidLabel, DiplomaticAction.Aid);
            SetAvailable(_trade, _tradeLabel, DiplomaticAction.Trade);
            SetAvailable(_security, _securityLabel, DiplomaticAction.Security);
            _pressure.interactable = Rules.CanDo(_state, _relation, DiplomaticAction.Pressure);
        }

        private void SetAvailable(Button button, TMP_Text label, DiplomaticAction action)
        {
            var available = Rules.CanDo(_state, _relation, action);
            button.interactable = available;
            label.alpha = available ? 1f : DisabledLabelAlpha;
        }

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
