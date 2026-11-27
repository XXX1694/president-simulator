using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.UI.Map
{
    public sealed class WaterShape : GeoShape
    {
        [SerializeField, Min(0)] private int _waterIndex;

        protected override GeoPolygon Polygon => Map != null && _waterIndex < Map.Waters.Count ? Map.Waters[_waterIndex] : null;

        public void SetWaterIndex(int index)
        {
            _waterIndex = index;
            SetVerticesDirty();
        }
    }
}
