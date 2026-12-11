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

        [Header("Appears when")]
        [SerializeField] private EventTrigger _trigger;
        [SerializeField] private string _triggerGroupId;
        [SerializeField] private float _triggerThreshold;
        [SerializeField] private bool _followUpOnly;
        [SerializeField] private string[] _playerCountryIds = Array.Empty<string>();

        public string Id => _id;
        public string Title => _title;
        public string Text => _text;
        public Sprite Art => _art;
        public int MinMonth => _minMonth;
        public IReadOnlyList<EventChoice> Choices => _choices;
        public EventTrigger Trigger => _trigger;
        public string TriggerGroupId => _triggerGroupId;
        public float TriggerThreshold => _triggerThreshold;
        public bool IsFollowUpOnly => _followUpOnly;
        public IReadOnlyList<string> PlayerCountryIds => _playerCountryIds;
    }
}
