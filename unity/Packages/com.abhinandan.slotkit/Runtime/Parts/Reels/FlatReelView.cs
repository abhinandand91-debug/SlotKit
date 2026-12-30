using UnityEngine;

namespace SlotKit
{
    /// <summary>A flat 2D reel. The symbols move straight down inside a mask.</summary>
    [AddComponentMenu("SlotKit/Flat Reel View")]
    public sealed class FlatReelView : ReelView
    {
        [SerializeField, Tooltip("The distance between two rows")]
        private float rowHeight = 190f;

        public void SetRowHeight(float height)
        {
            rowHeight = height;
        }

        protected override void Place(Transform symbol, float row)
        {
            float middleRow = (RowCount - 1) / 2f;
            symbol.localPosition = new Vector3(0f, (middleRow - row) * rowHeight, 0f);
        }
    }
}
