using System;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Military;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ArmyPanel : MonoBehaviour
    {
        private const float NeutralBand = 0.5f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private MapDefinition _map;
        [SerializeField] private StatRow _strength;
        [SerializeField] private StatRow _target;
        [SerializeField] private StatRow _readiness;
        [SerializeField] private StatRow _power;
        [SerializeField] private StatRow _pacts;
        [SerializeField] private StatRow _hostile;
        [SerializeField] private Image _strengthMeter;
        [SerializeField] private Image _readinessMeter;
        [SerializeField] private ActionButton _drills;
        [SerializeField] private ActionButton _rearm;
        [SerializeField] private ActionButton _parade;
        [SerializeField] private ActionButton _downsize;
        [SerializeField] private ActionButton _deploy;
        [SerializeField] private DeployTarget[] _targets = Array.Empty<DeployTarget>();
        [SerializeField] private TMP_Text _note;
        [SerializeField] private TMP_Text _position;

        private ArmyRules _rules;
        private GameState _state;
        private string _selectedId;

        public event Action Changed;
        public event Action<CountryDefinition> Deployed;

        private ArmyRules Rules => _rules ??= new ArmyRules(_balance);

        private void Awake()
        {
            _drills.Clicked += () => Order(ArmyOrder.Drills);
            _rearm.Clicked += () => Order(ArmyOrder.Rearm);
            _parade.Clicked += () => Order(ArmyOrder.Parade);
            _downsize.Clicked += () => Order(ArmyOrder.Downsize);
            _deploy.Clicked += Move;
            foreach (var target in _targets)
                target.Picked += Pick;
        }

        public void Bind(GameState state, TurnResolver resolver)
        {
            if (_state != state)
                _selectedId = null;
            _state = state;
            ShowCondition(resolver);
            ShowNeighbours();
            ShowOrders();
            ShowPosition();
        }

        private void ShowCondition(TurnResolver resolver)
        {
            var next = resolver.NextArmy(_state);
            _strength.Show(ArmyTexts.Trend(Format.Points(_state.Army), Format.Points(next)), Trend(next - _state.Army));
            _target.Show(Format.Points(resolver.Forecast(_state).ArmyTarget), _palette.Text);
            var readiness = Rules.NextReadiness(_state);
            _readiness.Show(ArmyTexts.Trend(Format.Points(_state.Readiness), Format.Points(readiness)), ReadinessColor(_state.Readiness));
            var power = Rules.CrisisStrength(_state, null, EventRules.CounterIntelBonus(_state));
            var bonus = _state.IsDeployed ? Format.SignedCompact(_balance.DeployCrisisBonus) : string.Empty;
            _power.Show(ArmyTexts.Power(Format.Points(power), bonus), Trend(power - _state.Army));
            Meter(_strengthMeter, _state.Army, _palette.Accent);
            Meter(_readinessMeter, _state.Readiness, ReadinessMeterColor(_state.Readiness));
        }

        private void ShowNeighbours()
        {
            var pacts = DiplomacyRules.SecurityCount(_state);
            var hostile = DiplomacyRules.HostileCount(_state);
            var pactText = pacts > 0 ? $"{pacts} · цель {Format.SignedCompact(pacts * _balance.SecurityArmyBonus)}" : "0";
            _pacts.Show(pactText, pacts > 0 ? _palette.Positive : _palette.TextDim);
            _hostile.Show(hostile.ToString(), hostile > 0 ? _palette.Negative : _palette.TextDim);
        }

        private void ShowOrders()
        {
            ShowOrder(_drills, ArmyOrder.Drills, ArmyTexts.Drills,
                ArmyTexts.Pair($"{Money(ArmyOrder.Drills)}, {ArmyTexts.Strength(Format.SignedCompact(_balance.DrillsArmyGain))}", ArmyTexts.Readiness(Format.SignedCompact(_balance.DrillsReadinessGain))));
            var rearmWait = Rules.RearmMonthsLeft(_state);
            ShowOrder(_rearm, ArmyOrder.Rearm, ArmyTexts.Rearm,
                rearmWait > 0 ? ArmyTexts.Wait(rearmWait) : ArmyTexts.Pair(Money(ArmyOrder.Rearm), ArmyTexts.Strength(Format.SignedCompact(_balance.RearmArmyGain))));
            ShowOrder(_parade, ArmyOrder.Parade, ArmyTexts.Parade, ParadeDetail());
            ShowOrder(_downsize, ArmyOrder.Downsize, ArmyTexts.Downsize,
                ArmyTexts.Pair(Format.SignedMoney(Rules.Refund(_state)), $"{ArmyTexts.Strength(Format.SignedCompact(-_balance.DownsizeArmyLoss))}, {ArmyTexts.Approval(Format.SignedCompact(-_balance.DownsizeApprovalLoss))}"));
            _note.text = Rules.OrderedThisMonth(_state) ? ArmyTexts.OrderGiven : ArmyTexts.OneOrder;
        }

        private string ParadeDetail()
        {
            var wait = Rules.ParadeMonthsLeft(_state);
            if (wait > 0)
                return ArmyTexts.Wait(wait);
            if (_state.Army < _balance.ParadeMinArmy)
                return ArmyTexts.NeedArmy(Format.Points(_balance.ParadeMinArmy));

            return ArmyTexts.Pair($"{Money(ArmyOrder.Parade)}, {ArmyTexts.Approval(Format.SignedCompact(_balance.ParadeApprovalGain))}", ArmyTexts.Readiness(Format.SignedCompact(-_balance.ParadeReadinessLoss)));
        }

        private void ShowOrder(ActionButton button, ArmyOrder order, string title, string detail)
        {
            button.Show(title, detail, Rules.CanOrder(_state, order));
        }

        private string Money(ArmyOrder order) => Format.SignedMoney(-Rules.Cost(_state, order));

        private void ShowPosition()
        {
            var deployed = _state.IsDeployed ? _map.FindCountry(_state.DeployedCountryId) : null;
            _position.text = deployed != null ? ArmyTexts.Deployed(deployed.DisplayName) : ArmyTexts.Barracks;
            _position.color = deployed != null ? _palette.Accent : _palette.TextDim;
            _selectedId = PickDefault();
            ShowTargets();
            ShowMove();
        }

        private string PickDefault()
        {
            if (!string.IsNullOrEmpty(_selectedId) && DiplomacyRules.Find(_state, _selectedId) != null)
                return _selectedId;
            if (_state.IsDeployed)
                return _state.DeployedCountryId;

            RelationState pick = null;
            foreach (var relation in _state.Relations)
            {
                if (pick == null || relation.Value < pick.Value)
                    pick = relation;
            }

            return pick?.CountryId;
        }

        private void ShowTargets()
        {
            var used = 0;
            foreach (var relation in _state.Relations)
            {
                var country = _map.FindCountry(relation.CountryId);
                if (country == null || used >= _targets.Length)
                    continue;

                var id = relation.CountryId;
                _targets[used++].Show(country, relation.Value, relation.HasSecurity, id == _selectedId, ArmyRules.IsDeployedAt(_state, id));
            }

            for (var i = used; i < _targets.Length; i++)
                _targets[i].Hide();
        }

        private void ShowMove()
        {
            var selected = string.IsNullOrEmpty(_selectedId) ? null : _map.FindCountry(_selectedId);
            if (selected == null)
            {
                _deploy.Show(ArmyTexts.StayInBarracks, ArmyTexts.NoNeighbours, false);
                return;
            }

            if (ArmyRules.IsDeployedAt(_state, _selectedId))
            {
                var detail = Rules.MovedThisMonth(_state) ? ArmyTexts.MovedThisMonth : ArmyTexts.RecallDetail;
                _deploy.Show(ArmyTexts.Recall, detail, Rules.CanRecall(_state));
                return;
            }

            var relation = DiplomacyRules.Find(_state, _selectedId);
            var moveDetail = relation is { HasSecurity: true }
                ? ArmyTexts.AllyRefused
                : Rules.MovedThisMonth(_state)
                    ? ArmyTexts.MovedThisMonth
                    : ArmyTexts.DeployDetail(Format.SignedMoney(-Rules.DeployCost(_state)), _balance.DeployRelationLoss, Format.SignedCompact(_balance.DeployCrisisBonus));
            _deploy.Show(ArmyTexts.DeployTitle(selected.DisplayName), moveDetail, Rules.CanDeploy(_state, _selectedId));
        }

        private void Pick(CountryDefinition country)
        {
            if (_state == null || country == null)
                return;

            _selectedId = country.Id;
            ShowTargets();
            ShowMove();
        }

        private void Move()
        {
            if (_state == null || string.IsNullOrEmpty(_selectedId))
                return;

            if (ArmyRules.IsDeployedAt(_state, _selectedId))
            {
                if (Rules.TryRecall(_state))
                    Changed?.Invoke();
                return;
            }

            var country = _map.FindCountry(_selectedId);
            if (country == null || !Rules.TryDeploy(_state, _selectedId, country.DisplayName))
                return;

            Changed?.Invoke();
            Deployed?.Invoke(country);
        }

        private static void Meter(Image meter, float value, Color color)
        {
            if (meter == null)
                return;

            meter.fillAmount = Mathf.Clamp01(value / ArmyRules.MaxStat);
            meter.color = color;
        }

        private Color ReadinessMeterColor(float readiness) => readiness >= _balance.BaseReadiness ? _palette.Positive : _palette.Warning;

        private Color Trend(float change) => Mathf.Abs(change) < NeutralBand ? _palette.Text : _palette.Tone(change, _palette.Text);

        private Color ReadinessColor(float readiness)
        {
            var gap = readiness - _balance.BaseReadiness;
            if (Mathf.Abs(gap) < NeutralBand)
                return _palette.Text;

            return gap > 0f ? _palette.Positive : _palette.Warning;
        }

        private void Order(ArmyOrder order)
        {
            if (_state != null && Rules.TryOrder(_state, order))
                Changed?.Invoke();
        }
    }
}
