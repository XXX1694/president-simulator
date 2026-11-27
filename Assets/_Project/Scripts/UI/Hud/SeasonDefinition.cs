using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.UI
{
    [CreateAssetMenu(menuName = "President Simulator/Season", fileName = "Season")]
    public sealed class SeasonDefinition : ScriptableObject
    {
        [SerializeField] private Season _season;
        [SerializeField] private string _title;
        [SerializeField] private Sprite _art;
        [SerializeField] private Sprite _particle;
        [SerializeField] private Color _particleColor = Color.white;
        [SerializeField, Range(0, 24)] private int _particleCount = 12;
        [SerializeField] private Vector2 _drift = new(0f, -20f);
        [SerializeField, Min(0f)] private float _sway = 6f;
        [SerializeField, Min(0f)] private float _swaySpeed = 1.5f;
        [SerializeField] private float _spin;
        [SerializeField] private Vector2 _size = new(4f, 8f);

        public Season Season => _season;
        public string Title => _title;
        public Sprite Art => _art;
        public Sprite Particle => _particle;
        public Color ParticleColor => _particleColor;
        public int ParticleCount => _particleCount;
        public Vector2 Drift => _drift;
        public float Sway => _sway;
        public float SwaySpeed => _swaySpeed;
        public float Spin => _spin;
        public Vector2 Size => _size;
    }
}
