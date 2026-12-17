using System;
using System.Collections.Generic;

namespace IndieFounder.UI01
{
    public enum FounderApp { StudioIde, Talent, Office, Shop, Research, Bank, Inbox, Company, Settings }

    public enum AppAvailability { Available, Locked, ComingSoon }

    public sealed class AppDescriptor
    {
        public readonly FounderApp App; public readonly string Label; public readonly string IconKey;
        public AppAvailability Availability; public string LockReason; public int Badge;
        public AppDescriptor(FounderApp app, string label, string icon, AppAvailability a = AppAvailability.Available)
        { App = app; Label = label; IconKey = icon; Availability = a; }
    }

    public enum OpenResult { Opened, AlreadyOpen, Closed, Locked, ComingSoon, Unknown }

    /// <summary>
    /// Founder OS window policy: at most one app window is open; opening another replaces it.
    /// The selected dock tile (purple) always equals the open app. Settings lives on the gear, not the dock.
    /// </summary>
    public sealed class FounderNavigation
    {
        readonly Dictionary<FounderApp, AppDescriptor> _apps = new Dictionary<FounderApp, AppDescriptor>();
        public FounderApp? OpenApp { get; private set; }
        public event Action<FounderApp?, FounderApp?> Changed;   // (previous, current)

        public IEnumerable<AppDescriptor> DockApps
        {
            get { foreach (var a in DefaultOrder) if (a != FounderApp.Settings && _apps.TryGetValue(a, out var d)) yield return d; }
        }

        public static readonly FounderApp[] DefaultOrder =
        {
            FounderApp.StudioIde, FounderApp.Talent, FounderApp.Office, FounderApp.Shop, FounderApp.Research,
            FounderApp.Bank, FounderApp.Inbox, FounderApp.Company, FounderApp.Settings,
        };

        public static FounderNavigation CreateDefault()
        {
            var n = new FounderNavigation();
            n.Register(new AppDescriptor(FounderApp.StudioIde, "Studio IDE", "code"));
            n.Register(new AppDescriptor(FounderApp.Talent, "Talent", "people"));
            n.Register(new AppDescriptor(FounderApp.Office, "Office", "chair"));
            n.Register(new AppDescriptor(FounderApp.Shop, "Shop", "cart"));
            n.Register(new AppDescriptor(FounderApp.Research, "Research", "flask"));
            n.Register(new AppDescriptor(FounderApp.Bank, "Bank", "chart"));
            n.Register(new AppDescriptor(FounderApp.Inbox, "Inbox", "mail"));
            n.Register(new AppDescriptor(FounderApp.Company, "Company", "building"));
            n.Register(new AppDescriptor(FounderApp.Settings, "Settings", "gear"));
            return n;
        }

        public void Register(AppDescriptor d) => _apps[d.App] = d;
        public AppDescriptor Get(FounderApp a) => _apps.TryGetValue(a, out var d) ? d : null;
        public bool IsSelected(FounderApp a) => OpenApp == a;

        public OpenResult Open(FounderApp a)
        {
            var d = Get(a);
            if (d == null) return OpenResult.Unknown;
            if (d.Availability == AppAvailability.Locked) return OpenResult.Locked;
            if (d.Availability == AppAvailability.ComingSoon) return OpenResult.ComingSoon;
            if (OpenApp == a) return OpenResult.AlreadyOpen;
            var prev = OpenApp; OpenApp = a;
            Changed?.Invoke(prev, a);
            return OpenResult.Opened;
        }

        /// <summary>Dock tap: opens, or closes when tapping the already-open app.</summary>
        public OpenResult Toggle(FounderApp a) => OpenApp == a ? Close() : Open(a);

        public OpenResult Close()
        {
            if (OpenApp == null) return OpenResult.Closed;
            var prev = OpenApp; OpenApp = null;
            Changed?.Invoke(prev, null);
            return OpenResult.Closed;
        }

        public void SetAvailability(FounderApp a, AppAvailability av, string reason = null)
        {
            var d = Get(a); if (d == null) return;
            d.Availability = av; d.LockReason = reason;
            if (av != AppAvailability.Available && OpenApp == a) Close();
        }
    }

    /// <summary>Safe-area insets in panel units. Rects use Unity's Screen convention (origin bottom-left, pixels).</summary>
    public readonly struct Insets
    {
        public readonly float Left, Right, Top, Bottom;
        public Insets(float l, float r, float t, float b) { Left = l; Right = r; Top = t; Bottom = b; }
        public override string ToString() => $"L{Left} R{Right} T{Top} B{Bottom}";
    }

    public static class SafeAreaMath
    {
        /// <param name="pixelsPerUnit">screen pixels per panel unit (PanelSettings scale); 1 for raw pixels</param>
        public static Insets Compute(float screenW, float screenH, float safeX, float safeY, float safeW, float safeH, float pixelsPerUnit = 1f)
        {
            if (screenW <= 0 || screenH <= 0 || pixelsPerUnit <= 0) return new Insets(0, 0, 0, 0);
            float l = Clamp(safeX), b = Clamp(safeY);
            float r = Clamp(screenW - (safeX + safeW)), t = Clamp(screenH - (safeY + safeH));
            return new Insets(l / pixelsPerUnit, r / pixelsPerUnit, t / pixelsPerUnit, b / pixelsPerUnit);
        }
        static float Clamp(float v) => v < 0 ? 0 : v;

        /// <summary>Pixels per panel unit at PanelSettings.scale = 1. UI Toolkit 6000.3 uses a linear match of the two ratios.</summary>
        public static float ScaleWithScreenSize(float screenW, float screenH, float refW, float refH, float match)
        {
            if (refW <= 0 || refH <= 0) return 1f;
            float w = screenW / refW, h = screenH / refH;
            float scale = w + (h - w) * Math.Min(1f, Math.Max(0f, match));
            return scale > 0 ? scale : 1f;
        }
    }
}
