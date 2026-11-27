using System;
using PresidentSimulator.Simulation;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class EndScreenView
    {
        private const string VictoryClassName = "end-card--victory";

        private readonly VisualElement _root;
        private readonly VisualElement _card;
        private readonly Label _title;
        private readonly Label _description;
        private readonly Label _date;
        private readonly Label _approval;
        private readonly Label _gdp;
        private readonly Label _treasury;
        private readonly Button _newTerm;

        public EndScreenView(VisualElement root)
        {
            _root = root;
            _card = root.Q<VisualElement>("end-card");
            _title = root.Q<Label>("end-title");
            _description = root.Q<Label>("end-description");
            _date = root.Q<Label>("end-date");
            _approval = root.Q<Label>("end-approval");
            _gdp = root.Q<Label>("end-gdp");
            _treasury = root.Q<Label>("end-treasury");
            _newTerm = root.Q<Button>("end-new-term");
            _newTerm.clicked += () => NewTermRequested?.Invoke();
            root.Q<Button>("end-main-menu").clicked += () => MainMenuRequested?.Invoke();
        }

        public event Action NewTermRequested;
        public event Action MainMenuRequested;

        public bool IsOpen => Overlay.IsShown(_root);

        public void Show(GameState state, string date)
        {
            _title.text = OutcomeTexts.Title(state.Outcome).ToUpperInvariant();
            _description.text = OutcomeTexts.Description(state.Outcome);
            _date.text = date;
            _approval.text = Format.Points(state.Approval) + "%";
            _gdp.text = Format.Money(state.Gdp);
            _treasury.text = Format.Money(state.Treasury);
            _card.EnableInClassList(VictoryClassName, OutcomeTexts.IsVictory(state.Outcome));
            Overlay.Show(_root);
            _newTerm.Focus();
        }

        public void Hide() => Overlay.Hide(_root);
    }
}
