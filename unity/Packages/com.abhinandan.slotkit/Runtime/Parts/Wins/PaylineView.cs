using System.Collections.Generic;
using UnityEngine;

namespace SlotKit
{
    /// <summary>Draws a line through winning symbols. WinPresenter tells it which ones.</summary>
    [AddComponentMenu("SlotKit/Payline View")]
    public sealed class PaylineView : SlotPart
    {
        [SerializeField]
        private LineGraphic line;

        [SerializeField, Tooltip("Only for 3D reels: the camera that shows them")]
        private Camera reelCamera;

        public void Setup(LineGraphic lineGraphic, Camera cameraOfReels)
        {
            line = lineGraphic;
            reelCamera = cameraOfReels;
        }

        protected override void Connect()
        {
            Hide();
        }

        protected override void Disconnect()
        {
        }

        public void ShowLine(List<GridPosition> positions)
        {
            line.Clear();
            foreach (GridPosition position in positions)
            {
                line.AddPoint(PointOf(Machine.SymbolAt(position).transform.position));
            }
        }

        public void Hide()
        {
            line.Clear();
        }

        // From the symbol's place in the world to the screen, and from the screen to the line's own space
        private Vector2 PointOf(Vector3 worldPosition)
        {
            Canvas canvas = line.canvas.rootCanvas;
            Camera canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            Camera symbolCamera = reelCamera != null ? reelCamera : canvasCamera;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(symbolCamera, worldPosition);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(line.rectTransform, screenPoint, canvasCamera, out Vector2 localPoint);
            return localPoint;
        }
    }
}
