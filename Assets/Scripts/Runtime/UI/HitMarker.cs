using UnityEngine;
using UnityEngine.UIElements;

namespace ARShooter.UI
{
    /// <summary>
    /// The X that snaps onto the crosshair when a shot lands: white for a hit, bigger and orange for the one that
    /// breaks the target. It sits where the player is already looking, so it confirms the hit at any distance.
    /// </summary>
    [UxmlElement]
    public partial class HitMarker : VisualElement
    {
        private const float Gap = 30f;
        private const float Arm = 34f;
        private const float BreakScale = 1.7f;
        private const float SnapScale = 0.55f;

        private static readonly Color Hit = new Color(0.97f, 1f, 1f);
        private static readonly Color Break = new Color(1f, 0.55f, 0.2f);

        private float _strength;
        private bool _broke;

        public HitMarker()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        /// <param name="strength">1 = just hit, 0 = nothing drawn.</param>
        public void Show(float strength, bool broke)
        {
            if (Mathf.Approximately(strength, _strength) && broke == _broke) return;
            _strength = strength;
            _broke = broke;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            float w = layout.width;
            float h = layout.height;
            if (_strength <= 0f || !(w > 0f) || !(h > 0f)) return;

            // Starts wide and snaps inward; stays solid at first and fades only in its second half.
            float scale = (1f + SnapScale * _strength * _strength) * (_broke ? BreakScale : 1f);
            float alpha = Mathf.Clamp01(_strength * 2f);
            Color color = _broke ? Break : Hit;
            color.a = alpha;
            var center = new Vector2(w * 0.5f, h * 0.5f);
            Strokes(context.painter2D, center, scale, 15f, new Color(0f, 0f, 0f, 0.5f * alpha));
            Strokes(context.painter2D, center, scale, 8f, color);
        }

        private static void Strokes(Painter2D painter, Vector2 center, float scale, float width, Color color)
        {
            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.lineCap = LineCap.Round;
            painter.BeginPath();
            for (int i = 0; i < 4; i++)
            {
                var way = new Vector2(i < 2 ? 0.7071f : -0.7071f, i % 2 == 0 ? 0.7071f : -0.7071f);
                painter.MoveTo(center + way * (Gap * scale));
                painter.LineTo(center + way * ((Gap + Arm) * scale));
            }

            painter.Stroke();
        }
    }
}
