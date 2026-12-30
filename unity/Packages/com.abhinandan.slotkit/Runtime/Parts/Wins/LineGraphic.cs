using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SlotKit
{
    /// <summary>Draws a line through a list of points in the UI. Unity has no UI line of its own.</summary>
    [AddComponentMenu("SlotKit/Line Graphic")]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LineGraphic : MaskableGraphic
    {
        [SerializeField, Min(1f)]
        private float thickness = 12f;

        private readonly List<Vector2> points = new List<Vector2>();

        public void Clear()
        {
            points.Clear();
            SetVerticesDirty();
        }

        /// <summary>Adds a point, in the local space of this object.</summary>
        public void AddPoint(Vector2 point)
        {
            points.Add(point);
            SetVerticesDirty();
        }

        // Unity calls this when the shape has to be built again
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            for (int pointIndex = 1; pointIndex < points.Count; pointIndex++)
            {
                AddSegment(mesh, points[pointIndex - 1], points[pointIndex]);
            }
        }

        // One straight piece of the line is a rectangle. It is a bit longer than needed, which closes the corners.
        private void AddSegment(VertexHelper mesh, Vector2 from, Vector2 to)
        {
            Vector2 along = (to - from).normalized * (thickness / 2f);
            var across = new Vector2(-along.y, along.x);
            int firstCorner = mesh.currentVertCount;
            mesh.AddVert(from - along - across, color, Vector4.zero);
            mesh.AddVert(from - along + across, color, Vector4.zero);
            mesh.AddVert(to + along + across, color, Vector4.zero);
            mesh.AddVert(to + along - across, color, Vector4.zero);
            mesh.AddTriangle(firstCorner, firstCorner + 1, firstCorner + 2);
            mesh.AddTriangle(firstCorner, firstCorner + 2, firstCorner + 3);
        }
    }
}
