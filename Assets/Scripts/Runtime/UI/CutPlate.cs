using UnityEngine;
using UnityEngine.UIElements;

namespace ARShooter.UI
{
    /// <summary>
    /// The dark plate behind every reading, with its bottom right corner cut off. Text over a live camera needs
    /// a plate of its own: the room behind it can be any colour.
    /// </summary>
    [UxmlElement]
    public partial class CutPlate : VisualElement
    {
        private Color _fill = new Color(0.02f, 0.063f, 0.09f, 0.78f);
        private float _cut = 34f;

        public CutPlate() => generateVisualContent += Draw;

        [UxmlAttribute]
        public Color Fill
        {
            get => _fill;
            set { _fill = value; MarkDirtyRepaint(); }
        }

        /// <summary>Size of the cut corner, in panel pixels.</summary>
        [UxmlAttribute]
        public float Cut
        {
            get => _cut;
            set { _cut = value; MarkDirtyRepaint(); }
        }

        private void Draw(MeshGenerationContext context)
        {
            float w = layout.width;
            float h = layout.height;
            if (!(w > 0f) || !(h > 0f)) return;
            float cut = Mathf.Min(_cut, Mathf.Min(w, h) * 0.6f);
            Painter2D painter = context.painter2D;
            painter.fillColor = _fill;
            painter.BeginPath();
            painter.MoveTo(new Vector2(0f, 0f));
            painter.LineTo(new Vector2(w, 0f));
            painter.LineTo(new Vector2(w, h - cut));
            painter.LineTo(new Vector2(w - cut, h));
            painter.LineTo(new Vector2(0f, h));
            painter.ClosePath();
            painter.Fill();
        }
    }

    /// <summary>The thin line that ties the ammo reading to the gun.</summary>
    [UxmlElement]
    public partial class LeaderLine : VisualElement
    {
        private static readonly Color Line = new Color(0.5f, 0.86f, 1f);

        public LeaderLine() => generateVisualContent += Draw;

        private void Draw(MeshGenerationContext context)
        {
            float w = layout.width;
            float h = layout.height;
            if (!(w > 0f) || !(h > 0f)) return;
            Painter2D painter = context.painter2D;
            painter.strokeColor = Line;
            painter.lineWidth = 4f;
            painter.BeginPath();
            painter.MoveTo(new Vector2(0f, 2f));
            painter.LineTo(new Vector2(w * 0.4f, 2f));
            painter.LineTo(new Vector2(w * 0.62f, h - 2f));
            painter.LineTo(new Vector2(w, h - 2f));
            painter.Stroke();
        }
    }
}
