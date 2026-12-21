// UI-01 Design System v1.1 — single source of truth for colours, type, shape and spacing.
// Pure C# (no UnityEngine) so it can be unit-tested outside the editor.
// The USS theme (Resources/UI01/IFTheme.uss) mirrors these values; DesignTokenTests
// fails if the two drift apart.
namespace IndieFounder.UI01
{
    public static class ColorTokens
    {
        public const string Background       = "#0B0F1A";
        public const string Surface          = "#141B2B";
        public const string SurfaceSecondary = "#1E2A45";
        public const string Glass            = "#2A3352";
        public const string Panel            = "#242C46";
        public const string BrandPurple      = "#6C5CE7";
        public const string PrimaryCta       = "#FFB347";
        public const string Success          = "#16A34A";
        public const string Warning          = "#F59E0B";
        public const string Danger           = "#B91C1C";
        public const string ErrorIndicator   = "#EF4444";
        public const string Gold             = "#FACC15";
        public const string TextPrimary      = "#F8FAFC";
        public const string TextSecondary    = "#CBD5E1";
        public const string Neutral          = "#334155";
        public const string White            = "#FFFFFF";

        /// <summary>Every token by its USS variable name (without the leading "--if-color-").</summary>
        public static readonly (string Name, string Hex)[] All =
        {
            ("background", Background), ("surface", Surface), ("surface-secondary", SurfaceSecondary),
            ("glass", Glass), ("panel", Panel), ("brand-purple", BrandPurple), ("primary-cta", PrimaryCta),
            ("success", Success), ("warning", Warning), ("danger", Danger), ("error-indicator", ErrorIndicator),
            ("gold", Gold), ("text-primary", TextPrimary), ("text-secondary", TextSecondary), ("neutral", Neutral),
        };
    }

    public readonly struct TypeStyle
    {
        public readonly string Name; public readonly int Size; public readonly int Weight; public readonly bool Mono;
        public TypeStyle(string name, int size, int weight, bool mono = false) { Name = name; Size = size; Weight = weight; Mono = mono; }
    }

    /// <summary>Sizes are at the 2532×1170 reference resolution (PanelSettings scales them).</summary>
    public static class TypographyTokens
    {
        public const string PrimaryFont = "Inter";
        public const string MonoFont = "IBM Plex Mono";
        public static readonly TypeStyle H1 = new TypeStyle("h1", 48, 700);
        public static readonly TypeStyle H2 = new TypeStyle("h2", 36, 700);
        public static readonly TypeStyle H3 = new TypeStyle("h3", 28, 600);
        public static readonly TypeStyle Body = new TypeStyle("body", 22, 400);
        public static readonly TypeStyle BodySmall = new TypeStyle("body-small", 20, 400);
        public static readonly TypeStyle Caption = new TypeStyle("caption", 18, 500);
        public static readonly TypeStyle ResourceNumber = new TypeStyle("resource-number", 24, 600, mono: true);
        public static readonly TypeStyle[] All = { H1, H2, H3, Body, BodySmall, Caption, ResourceNumber };
    }

    public static class ShapeTokens
    {
        public const int RadiusChip = 12, RadiusButton = 14, RadiusCard = 16, RadiusPanel = 20, RadiusModal = 24;
        public static readonly int[] Spacing = { 4, 8, 12, 16, 20, 24, 32, 40 };
        public const int MinTouchTarget = 48;
        public const int GlassBlurMin = 10, GlassBlurMax = 20;
        public const int ShadowOffsetY = 8, ShadowBlur = 24; public const float ShadowOpacity = 0.35f;
        public static readonly (int W, int H) ReferenceResolution = (2532, 1170);
    }
}
