using UnityEngine;
using UnityEngine.UIElements;

namespace ARShooter.UI
{
    /// <summary>
    /// Shows that the player was hit and from where: an orange glow on that edge of the screen and an arc
    /// around the crosshair. Covers the whole screen and never takes touches.
    /// </summary>
    [UxmlElement]
    public partial class HitIndicator : VisualElement
    {
        private const float ArcRadius = 180f;
        private const float ArcHalfDegrees = 42f;
        private const float GlowDepth = 0.34f;

        private static readonly Color Glow = new Color(1f, 0.43f, 0.12f);
        private static readonly Color Arc = new Color(1f, 0.7f, 0.48f);

        private float _bearing;
        private float _strength;

        public HitIndicator()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        /// <param name="bearing">0 = in front (top of the screen), 90 = right, 180 = behind, -90 = left.</param>
        /// <param name="strength">0 = nothing drawn, 1 = just hit.</param>
        public void Show(float bearing, float strength)
        {
            if (Mathf.Approximately(bearing, _bearing) && Mathf.Approximately(strength, _strength)) return;
            _bearing = bearing;
            _strength = strength;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            float w = layout.width;
            float h = layout.height;
            if (_strength <= 0.01f || !(w > 0f) || !(h > 0f)) return;

            float radians = _bearing * Mathf.Deg2Rad;
            var toward = new Vector2(Mathf.Sin(radians), -Mathf.Cos(radians));
            float depth = h * GlowDepth * 1.6f;
            Edge(context, toward.x, new Vector2(w, 0f), new Vector2(w, h), new Vector2(-depth, 0f));
            Edge(context, -toward.x, new Vector2(0f, h), new Vector2(0f, 0f), new Vector2(depth, 0f));
            Edge(context, -toward.y, new Vector2(0f, 0f), new Vector2(w, 0f), new Vector2(0f, depth));
            Edge(context, toward.y, new Vector2(w, h), new Vector2(0f, h), new Vector2(0f, -depth));

            Painter2D painter = context.painter2D;
            var center = new Vector2(w * 0.5f, h * 0.5f);
            float middle = _bearing - 90f;
            ArcStroke(painter, center, middle, 26f, new Color(0.16f, 0.05f, 0f, 0.5f * _strength));
            Color arc = Arc;
            arc.a = _strength;
            ArcStroke(painter, center, middle, 14f, arc);
        }

        private static void ArcStroke(Painter2D painter, Vector2 center, float middle, float width, Color color)
        {
            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.lineCap = LineCap.Round;
            painter.BeginPath();
            painter.Arc(center, ArcRadius, middle - ArcHalfDegrees, middle + ArcHalfDegrees);
            painter.Stroke();
        }

        private void Edge(MeshGenerationContext context, float facing, Vector2 from, Vector2 to, Vector2 inward)
        {
            float alpha = Mathf.Clamp01(facing) * _strength * 0.8f;
            if (alpha <= 0.01f) return;
            Color solid = Glow;
            solid.a = alpha;
            Color clear = Glow;
            clear.a = 0f;
            MeshWriteData mesh = context.Allocate(4, 6);
            mesh.SetNextVertex(Corner(from, solid));
            mesh.SetNextVertex(Corner(to, solid));
            mesh.SetNextVertex(Corner(to + inward, clear));
            mesh.SetNextVertex(Corner(from + inward, clear));
            mesh.SetNextIndex(0);
            mesh.SetNextIndex(1);
            mesh.SetNextIndex(2);
            mesh.SetNextIndex(0);
            mesh.SetNextIndex(2);
            mesh.SetNextIndex(3);
        }

        private static Vertex Corner(Vector2 position, Color tint) =>
            new Vertex { position = new Vector3(position.x, position.y, Vertex.nearZ), tint = tint };
    }
}
