using UnityEngine;
using UnityEngine.UIElements;

namespace ARShooter.UI
{
    /// <summary>
    /// The sight button's face: a ring with four ticks and a dot. Outlined when aiming is off, filled when the
    /// sight is up, and dimmed while it waits for the player to stand still.
    /// </summary>
    [UxmlElement]
    public partial class SightIcon : VisualElement
    {
        private static readonly Color Back = new Color(0.02f, 0.063f, 0.09f, 0.78f);
        private static readonly Color You = new Color(0.5f, 0.86f, 1f);
        private static readonly Color Line = new Color(0.95f, 0.98f, 0.99f);

        private bool _on;
        private bool _waiting;

        public SightIcon()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        /// <param name="on">Aiming is switched on.</param>
        /// <param name="waiting">It is on, but the sight is down for now.</param>
        public void Show(bool on, bool waiting)
        {
            if (on == _on && waiting == _waiting) return;
            _on = on;
            _waiting = waiting;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            float size = Mathf.Min(layout.width, layout.height);
            if (!(size > 0f)) return;
            var center = new Vector2(layout.width * 0.5f, layout.height * 0.5f);
            bool filled = _on && !_waiting;
            Painter2D painter = context.painter2D;

            painter.fillColor = filled ? You : Back;
            painter.BeginPath();
            painter.Arc(center, size * 0.5f, 0f, 360f);
            painter.Fill();

            Color ink = filled ? Back : _on ? You : Line;
            ink.a = 1f;
            painter.strokeColor = ink;
            painter.fillColor = ink;
            painter.lineWidth = size * 0.045f;
            painter.BeginPath();
            painter.Arc(center, size * 0.25f, 0f, 360f);
            painter.Stroke();
            painter.BeginPath();
            for (int i = 0; i < 4; i++)
            {
                var way = new Vector2(i == 0 ? 1f : i == 1 ? -1f : 0f, i == 2 ? 1f : i == 3 ? -1f : 0f);
                painter.MoveTo(center + way * (size * 0.18f));
                painter.LineTo(center + way * (size * 0.36f));
            }

            painter.Stroke();
            painter.BeginPath();
            painter.Arc(center, size * 0.035f, 0f, 360f);
            painter.Fill();
        }
    }

    /// <summary>The dot and ring you see through the sight. Drawn on the HUD so it is sharp and always exactly on the aim point.</summary>
    [UxmlElement]
    public partial class Reticle : VisualElement
    {
        private static readonly Color Bright = new Color(0.75f, 0.95f, 1f);
        private static readonly Color Shade = new Color(0f, 0.05f, 0.08f, 0.55f);

        public Reticle()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        private void Draw(MeshGenerationContext context)
        {
            float size = Mathf.Min(layout.width, layout.height);
            if (!(size > 0f)) return;
            var center = new Vector2(layout.width * 0.5f, layout.height * 0.5f);
            Painter2D painter = context.painter2D;
            Ring(painter, center, size * 0.42f, 7f, Shade);
            Ring(painter, center, size * 0.42f, 3.5f, Bright);
            Dot(painter, center, 8.5f, Shade);
            Dot(painter, center, 5.5f, Bright);
        }

        private static void Ring(Painter2D painter, Vector2 center, float radius, float width, Color color)
        {
            painter.strokeColor = color;
            painter.lineWidth = width;
            for (int i = 0; i < 4; i++)
            {
                painter.BeginPath();
                painter.Arc(center, radius, i * 90f + 14f, i * 90f + 76f);
                painter.Stroke();
            }
        }

        private static void Dot(Painter2D painter, Vector2 center, float radius, Color color)
        {
            painter.fillColor = color;
            painter.BeginPath();
            painter.Arc(center, radius, 0f, 360f);
            painter.Fill();
        }
    }
}
