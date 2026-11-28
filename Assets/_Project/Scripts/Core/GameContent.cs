using System;
using System.Collections.Generic;
using PresidentSimulator.Events;
using PresidentSimulator.Laws;
using PresidentSimulator.Promises;
using PresidentSimulator.Society;
using PresidentSimulator.Technology;
using UnityEngine;

namespace PresidentSimulator.Core
{
    [CreateAssetMenu(menuName = "President Simulator/Game Content", fileName = "GameContent")]
    public sealed class GameContent : ScriptableObject
    {
        [SerializeField] private EventDefinition[] _events = Array.Empty<EventDefinition>();
        [SerializeField] private PromiseDefinition[] _promises = Array.Empty<PromiseDefinition>();
        [SerializeField] private TechDefinition[] _techs = Array.Empty<TechDefinition>();
        [SerializeField] private LawDefinition[] _laws = Array.Empty<LawDefinition>();
        [SerializeField] private SocialGroupDefinition[] _groups = Array.Empty<SocialGroupDefinition>();

        public IReadOnlyList<EventDefinition> Events => _events;
        public IReadOnlyList<PromiseDefinition> Promises => _promises;
        public IReadOnlyList<TechDefinition> Techs => _techs;
        public IReadOnlyList<LawDefinition> Laws => _laws;
        public IReadOnlyList<SocialGroupDefinition> Groups => _groups;
    }
}
