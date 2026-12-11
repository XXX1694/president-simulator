using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class LabelFootprint
    {
        [SerializeField, Min(0f)] private float _widthPerCharacter = 4.2f;
        [SerializeField, Min(0f)] private float _heightPerSize = 6.5f;
        [SerializeField, Min(0f)] private float _margin = 0.4f;

        public float WidthPerCharacter => _widthPerCharacter;
        public float HeightPerSize => _heightPerSize;
        public float Margin => _margin;
    }
}
