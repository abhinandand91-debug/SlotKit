using UnityEngine;

namespace SlotKit
{
    /// <summary>A 3D reel. The symbols turn around a drum, like in a real slot machine.</summary>
    [AddComponentMenu("SlotKit/Drum Reel View")]
    public sealed class DrumReelView : ReelView
    {
        [SerializeField, Tooltip("The distance between two rows, measured along the drum")]
        private float rowHeight = 1.9f;

        [SerializeField, Tooltip("A smaller drum looks rounder")]
        private float drumRadius = 3.4f;

        public void SetSize(float height, float radius)
        {
            rowHeight = height;
            drumRadius = radius;
        }

        protected override void Place(Transform symbol, float row)
        {
            // The middle row faces the player. Every other row is turned away by its distance from the middle.
            float middleRow = (RowCount - 1) / 2f;
            float angle = (middleRow - row) * rowHeight / drumRadius;
            float height = Mathf.Sin(angle) * drumRadius;
            float depth = (1f - Mathf.Cos(angle)) * drumRadius;
            symbol.localPosition = new Vector3(0f, height, depth);
            symbol.localRotation = Quaternion.Euler(angle * Mathf.Rad2Deg, 0f, 0f);
        }
    }
}
