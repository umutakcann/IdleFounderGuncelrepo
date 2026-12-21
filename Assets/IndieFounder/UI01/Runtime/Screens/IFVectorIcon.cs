using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    /// <summary>Small vector glyphs drawn with Painter2D (Inter has no gear/close glyphs). Colour follows the element's text colour.</summary>
    [UxmlElement]
    public partial class IFVectorIcon : VisualElement
    {
        public enum Shape
        {
            Gear, Close, Check, Hawk, Code, People, Chair, Cart, Flask, Chart, Mail, Building,
            Desk, Camera, Arcade, Server, Plant, Sofa, Message, User
        }

        public static Shape FromKey(string key) => key switch
        {
            "code" => Shape.Code, "people" => Shape.People, "chair" => Shape.Chair,
            "cart" => Shape.Cart, "flask" => Shape.Flask, "chart" => Shape.Chart,
            "mail" => Shape.Mail, "building" => Shape.Building, "gear" => Shape.Gear,
            "camera" => Shape.Camera, "server" => Shape.Server, "arcade" => Shape.Arcade,
            "plant" => Shape.Plant, "sofa" => Shape.Sofa, _ => Shape.Desk
        };

        public static void Attach(VisualElement host, Shape shape, float size)
        {
            var glyph = new IFVectorIcon(shape);
            glyph.style.width = size;
            glyph.style.height = size;
            host.style.alignItems = Align.Center;
            host.style.justifyContent = Justify.Center;
            host.Add(glyph);
        }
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
            // Unit coordinates in a 24 px icon box. Round strokes scale with the panel.
            Vector2 At(float x, float y) => center + new Vector2(x - 12, y - 12) * (s / 24);
            void Line(params int[] xy)
            {
                p.BeginPath();
                p.MoveTo(At(xy[0], xy[1]));
                for (int i = 2; i < xy.Length; i += 2) p.LineTo(At(xy[i], xy[i + 1]));
                p.Stroke();
            }
            void Ring(int x, int y, int radius)
            {
                p.BeginPath();
                p.Arc(At(x, y), radius * s / 24, Angle.Degrees(0), Angle.Degrees(360));
                p.ClosePath();
                p.Stroke();
            }
            p.lineWidth = s * .082f;
            switch (_shape)
            {
                case Shape.Hawk:
                    Line(2,4, 12,10, 22,4, 18,14, 14,15, 12,20, 10,15, 6,14, 2,4);
                    Line(6,10, 10,12); Line(18,10, 14,12); break;
                case Shape.Code:
                    Line(7,7, 2,12, 7,17); Line(17,7, 22,12, 17,17);
                    Line(14,4, 10,20); break;
                case Shape.User:
                    Ring(12,8,4); Line(4,21, 5,17, 9,15, 15,15, 19,17, 20,21); break;
                case Shape.People:
                    Ring(9,8,4); Line(2,20, 3,17, 6,15, 12,15, 15,17, 16,20);
                    Line(16,5, 19,6, 20,9, 18,12); Line(18,15, 21,17, 22,20); break;
                case Shape.Chair:
                    Line(6,13, 5,4, 19,4, 18,13);
                    Line(3,11, 4,16, 20,16, 21,11); Line(7,16, 6,21); Line(17,16, 18,21); break;
                case Shape.Cart:
                    Line(2,4, 5,4, 8,16, 19,16, 22,7, 6,7); Ring(10,20,1); Ring(18,20,1); break;
                case Shape.Flask:
                    Line(8,3, 16,3); Line(10,4, 10,10, 4,19, 5,21, 19,21, 20,19, 14,10, 14,4);
                    Line(8,14, 16,14); break;
                case Shape.Chart:
                    Line(3,3, 3,21, 21,21); Line(7,16, 7,12); Line(13,16, 13,8);
                    Line(19,16, 19,4); break;
                case Shape.Mail:
                    Line(2,5, 22,5, 22,19, 2,19, 2,5, 12,13, 22,5); break;
                case Shape.Building:
                    Line(2,21, 22,21); Line(5,21, 5,3, 15,3, 15,21); Line(15,10, 20,10, 20,21);
                    Line(9,7, 11,7); Line(9,11, 11,11); Line(10,16, 10,20); break;
                case Shape.Desk:
                    Line(2,14, 22,14); Line(5,14, 5,21); Line(19,14, 19,21);
                    Line(6,3, 18,3, 18,10, 6,10, 6,3); Line(12,10, 12,14); break;
                case Shape.Camera:
                    Line(3,5, 15,5, 15,17, 3,17, 3,5); Line(15,10, 21,7, 21,15, 15,12);
                    Line(9,17, 9,21); Ring(8,10,2); break;
                case Shape.Arcade:
                    Line(5,3, 19,3, 18,12, 21,15, 20,21, 4,21, 3,15, 6,12, 5,3);
                    Line(9,7, 9,9, 15,9, 15,7); Line(4,15, 20,15); break;
                case Shape.Server:
                    Line(4,4, 20,4, 20,20, 4,20, 4,4); Line(4,12, 20,12);
                    Line(8,8, 10,8); Line(8,16, 10,16); break;
                case Shape.Plant:
                    Line(6,14, 18,14, 16,21, 8,21, 6,14); Line(12,14, 12,10, 15,5, 20,4, 19,9, 12,11);
                    Line(12,11, 6,10, 4,5, 9,6, 12,10); break;
                case Shape.Sofa:
                    Line(5,11, 5,6, 19,6, 19,11); Line(2,11, 6,11, 6,14, 18,14, 18,11, 22,11, 22,18, 2,18, 2,11);
                    Line(5,18, 5,20); Line(19,18, 19,20); break;
                case Shape.Message:
                    Line(3,4, 21,4, 21,16, 11,16, 5,21, 5,16, 3,16, 3,4);
                    Line(8,10, 16,10); break;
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
