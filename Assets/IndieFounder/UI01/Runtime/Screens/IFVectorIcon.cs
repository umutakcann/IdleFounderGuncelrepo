using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    /// <summary>Small vector glyphs drawn with Painter2D (Inter has no gear/close glyphs). Colour follows the element's text colour.</summary>
    [UxmlElement]
    public partial class IFVectorIcon : VisualElement
    {
        public enum Shape { Gear, Close, Check }
        Shape _shape;
        [UxmlAttribute] public Shape IconShape { get => _shape; set { _shape = value; MarkDirtyRepaint(); } }

        public IFVectorIcon() : this(Shape.Gear) { }
        public IFVectorIcon(Shape shape)
        {
            _shape = shape;
            AddToClassList("if-vector-icon");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        void Draw(MeshGenerationContext ctx)
        {
            var r = contentRect; if (r.width <= 0 || r.height <= 0) return;
            var p = ctx.painter2D;
            var c = resolvedStyle.color;
            float s = Mathf.Min(r.width, r.height);
            var center = r.center;
            p.strokeColor = c; p.fillColor = c; p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
            switch (_shape)
            {
                case Shape.Close:
                    p.lineWidth = s * 0.12f; float k = s * 0.3f;
                    p.BeginPath(); p.MoveTo(center + new Vector2(-k, -k)); p.LineTo(center + new Vector2(k, k));
                    p.MoveTo(center + new Vector2(k, -k)); p.LineTo(center + new Vector2(-k, k)); p.Stroke();
                    break;
                case Shape.Check:
                    p.lineWidth = s * 0.14f;
                    p.BeginPath(); p.MoveTo(center + new Vector2(-s * 0.3f, 0)); p.LineTo(center + new Vector2(-s * 0.08f, s * 0.22f));
                    p.LineTo(center + new Vector2(s * 0.32f, -s * 0.25f)); p.Stroke();
                    break;
                default:
                    // eight teeth + ring
                    p.lineWidth = s * 0.14f;
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI / 4f; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                        p.BeginPath(); p.MoveTo(center + d * s * 0.28f); p.LineTo(center + d * s * 0.44f); p.Stroke();
                    }
                    p.lineWidth = s * 0.12f;
                    p.BeginPath(); p.Arc(center, s * 0.24f, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Stroke();
                    break;
            }
        }
    }
}
