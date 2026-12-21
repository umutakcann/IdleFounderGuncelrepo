using System;
using System.Globalization;

namespace IndieFounder.UI01
{
    /// <summary>sRGB colour in 0..1 with alpha. Engine-independent (Unity's Color is converted at the edge).</summary>
    public readonly struct Rgba
    {
        public readonly float R, G, B, A;
        public Rgba(float r, float g, float b, float a = 1f) { R = r; G = g; B = b; A = a; }

        public static Rgba FromHex(string hex)
        {
            if (string.IsNullOrEmpty(hex)) throw new ArgumentException("empty colour");
            var h = hex.TrimStart('#');
            if (h.Length != 6 && h.Length != 8) throw new ArgumentException("expected #RRGGBB or #RRGGBBAA: " + hex);
            float P(int i) => int.Parse(h.Substring(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255f;
            return new Rgba(P(0), P(2), P(4), h.Length == 8 ? P(6) : 1f);
        }

        public Rgba WithAlpha(float a) => new Rgba(R, G, B, a);

        public string ToHex()
        {
            int C(float v) => (int)Math.Round(Math.Max(0, Math.Min(1, v)) * 255);
            return "#" + C(R).ToString("X2") + C(G).ToString("X2") + C(B).ToString("X2");
        }
    }

    /// <summary>WCAG 2.x contrast maths.</summary>
    public static class ColorMath
    {
        public const double AaNormal = 4.5, AaLarge = 3.0;

        static double Lin(float c) => c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);

        public static double RelativeLuminance(Rgba c) => 0.2126 * Lin(c.R) + 0.7152 * Lin(c.G) + 0.0722 * Lin(c.B);

        /// <summary>Contrast of two opaque colours (alpha ignored — composite first with <see cref="Over"/>).</summary>
        public static double Contrast(Rgba a, Rgba b)
        {
            double la = RelativeLuminance(a), lb = RelativeLuminance(b);
            return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
        }

        public static double Contrast(string hexA, string hexB) => Contrast(Rgba.FromHex(hexA), Rgba.FromHex(hexB));

        /// <summary>Source-over composite of a translucent colour on an opaque backdrop (glass panels, overlays).</summary>
        public static Rgba Over(Rgba top, Rgba backdrop)
        {
            float a = top.A;
            return new Rgba(top.R * a + backdrop.R * (1 - a), top.G * a + backdrop.G * (1 - a), top.B * a + backdrop.B * (1 - a), 1f);
        }

        /// <summary>Linear blend toward another colour (used for hover/pressed tints).</summary>
        public static Rgba Mix(Rgba a, Rgba b, float t) =>
            new Rgba(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t, a.A + (b.A - a.A) * t);

        public static bool PassesAa(Rgba text, Rgba bg, bool largeText = false) => Contrast(text, bg) >= (largeText ? AaLarge : AaNormal);
    }
}
