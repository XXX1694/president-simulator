using System;
using System.Collections.Generic;
using PresidentSimulator.Controls;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PresidentSimulator.UI
{
    public sealed class GameHotkeys : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private GameController _game;
        [SerializeField] private HudDock _sectionDock;
        [SerializeField] private HudDock _mapDock;
        [SerializeField] private Drawer _policy;
        [SerializeField] private Drawer _diplomacy;
        [SerializeField] private Drawer _economy;
        [SerializeField] private Drawer _army;
        [SerializeField] private Drawer _laws;
        [SerializeField] private Drawer _intel;
        [SerializeField] private Drawer _journal;
        [SerializeField] private Drawer _alerts;
        [SerializeField] private MapLayerBar _layers;
        [SerializeField] private EventPopup _event;
        [SerializeField] private PromisePopup _promise;
        [SerializeField] private NegotiationScreen _negotiation;

        private readonly List<(InputAction Action, Action<InputAction.CallbackContext> Handler)> _bindings = new();

        private void Awake()
        {
            ControlBindings.EnsureLoaded(_input);
            OnMap(InputActionNames.Policy, () => _sectionDock.Toggle(_policy));
            OnMap(InputActionNames.Diplomacy, () => _sectionDock.Toggle(_diplomacy));
            OnMap(InputActionNames.Economy, () => _sectionDock.Toggle(_economy));
            OnMap(InputActionNames.Army, () => _sectionDock.Toggle(_army));
            OnMap(InputActionNames.Laws, () => _sectionDock.Toggle(_laws));
            OnMap(InputActionNames.Intel, () => _sectionDock.Toggle(_intel));
            OnMap(InputActionNames.Journal, () => _mapDock.Toggle(_journal));
            OnMap(InputActionNames.Alerts, () => _mapDock.Toggle(_alerts));
            OnMap(InputActionNames.LayerRelations, _layers.ToggleFills);
            OnMap(InputActionNames.LayerLabels, _layers.ToggleLabels);
            OnMap(InputActionNames.LayerCapitals, _layers.TogglePins);
            OnMap(InputActionNames.Home, _game.FocusPlayer);
            On(InputActionNames.Science, _game.ToggleTech);
            OnChoice(InputActionNames.Choice1, 0);
            OnChoice(InputActionNames.Choice2, 1);
            OnChoice(InputActionNames.Choice3, 2);
            OnChoice(InputActionNames.Choice4, 3);
        }

        private void OnEnable()
        {
            foreach (var (action, handler) in _bindings)
                action.performed += handler;
        }

        private void OnDisable()
        {
            foreach (var (action, handler) in _bindings)
                action.performed -= handler;
        }

        private void On(string actionName, Action handler) => _bindings.Add((_input.FindAction(actionName, true), _ => handler()));

        private void OnMap(string actionName, Action handler)
        {
            On(actionName, () =>
            {
                if (_game.AcceptsHotkeys)
                    handler();
            });
        }

        private void OnChoice(string actionName, int index) => On(actionName, () => Choose(index));

        private void Choose(int index)
        {
            if (_event.IsOpen)
                _event.Press(index);
            else if (_promise.IsOpen)
                _promise.Press(index);
            else if (_negotiation.IsOpen)
                _negotiation.Press(index);
        }
    }
}
