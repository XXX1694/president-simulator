using System;
using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Events
{
    [CreateAssetMenu(menuName = "President Simulator/Event", fileName = "Event")]
    public sealed class EventDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField] private string _text;
        [SerializeField] private Sprite _art;
        [SerializeField, Min(0)] private int _minMonth;
        [SerializeField] private EventChoice[] _choices = Array.Empty<EventChoice>();

        public string Id => _id;
        public string Title => _title;
        public string Text => _text;
        public Sprite Art => _art;
        public int MinMonth => _minMonth;
        public IReadOnlyList<EventChoice> Choices => _choices;
    }
}
