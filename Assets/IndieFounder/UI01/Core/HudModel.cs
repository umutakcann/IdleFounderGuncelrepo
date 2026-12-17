using System;
using System.Collections.Generic;
using System.Globalization;

namespace IndieFounder.UI01
{
    /// <summary>The four HUD resources, in display order (§11). Nothing else belongs in the top bar.</summary>
    public enum HudResource { Cash = 0, Reputation = 1, Fans = 2, Team = 3 }

    /// <summary>
    /// One read of the game state for the HUD. Fans/Reputation are nullable on purpose: if the game
    /// has no such system yet the chip shows "—" and an "unavailable" state instead of an invented number.
    /// </summary>
    public readonly struct ResourceSnapshot : IEquatable<ResourceSnapshot>
    {
        public readonly long Cash;
        public readonly int? Reputation;   // 0..100 (clamped on construction)
        public readonly long? Fans;
        public readonly int TeamCount, TeamCapacity;

        public ResourceSnapshot(long cash, int? reputation, long? fans, int teamCount, int teamCapacity)
        {
            Cash = cash;
            Reputation = reputation.HasValue ? HudFormat.ClampReputation(reputation.Value) : (int?)null;
            Fans = fans.HasValue ? Math.Max(0, fans.Value) : (long?)null;
            TeamCount = Math.Max(0, teamCount);
            TeamCapacity = Math.Max(1, teamCapacity);
        }

        public bool Equals(ResourceSnapshot o) =>
            Cash == o.Cash && Reputation == o.Reputation && Fans == o.Fans && TeamCount == o.TeamCount && TeamCapacity == o.TeamCapacity;
        public override bool Equals(object obj) => obj is ResourceSnapshot o && Equals(o);
        public override int GetHashCode() => (Cash, Reputation, Fans, TeamCount, TeamCapacity).GetHashCode();
    }

    /// <summary>Adapter the game implements. Keeps the HUD free of direct IFGame/Balance references.</summary>
    public interface IHudDataSource
    {
        ResourceSnapshot Read();
        /// <summary>Raised by the game when any HUD value may have changed. Sources without events may never raise it;
        /// the binder then falls back to a low-frequency check (see HudBinder).</summary>
        event Action Changed;
    }

    public static class HudFormat
    {
        public const string Unavailable = "—";
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static int ClampReputation(int v) => v < 0 ? 0 : v > 100 ? 100 : v;

        /// <summary>$12,500 · -$300 · $1.25M · $3.4B. Full digits below one million so small changes stay visible.</summary>
        public static string Cash(long v)
        {
            string sign = v < 0 ? "-" : "";
            return sign + "$" + GroupedMagnitude(Math.Abs((decimal)v));
        }

        /// <summary>14,320 · 1.2M (chip width stays bounded).</summary>
        public static string Fans(long? v) => v.HasValue ? Grouped(Math.Max(0, v.Value)) : Unavailable;

        public static string Reputation(int? v) => v.HasValue ? ClampReputation(v.Value).ToString(Inv) : Unavailable;

        public static string Team(int count, int capacity) => Math.Max(0, count).ToString(Inv) + "/" + Math.Max(1, capacity).ToString(Inv);

        public static string Grouped(long a) => GroupedMagnitude(a);

        static string GroupedMagnitude(decimal a)
        {
            if (a < 1_000_000) return a.ToString("#,0", Inv);
            if (a < 1_000_000_000) return Compact(a / 1_000_000m) + "M";
            return Compact(a / 1_000_000_000m) + "B";
        }

        static string Compact(decimal x)
        {
            // 1.25M, 12.5M, 125M — three significant digits, truncated (never rounds up past what the player owns).
            decimal t = x >= 100 ? Math.Floor(x) : x >= 10 ? Math.Floor(x * 10) / 10 : Math.Floor(x * 100) / 100;
            return t.ToString(x >= 100 ? "0" : x >= 10 ? "0.#" : "0.##", Inv);
        }

        public static string Format(HudResource r, ResourceSnapshot s)
        {
            switch (r)
            {
                case HudResource.Cash: return Cash(s.Cash);
                case HudResource.Reputation: return Reputation(s.Reputation);
                case HudResource.Fans: return Fans(s.Fans);
                case HudResource.Team: return Team(s.TeamCount, s.TeamCapacity);
                default: throw new ArgumentOutOfRangeException(nameof(r));
            }
        }

        /// <summary>Accessible label, so state is never conveyed by colour/icon alone.</summary>
        public static string AccessibleLabel(HudResource r, ResourceSnapshot s)
        {
            switch (r)
            {
                case HudResource.Cash: return "Cash " + Cash(s.Cash);
                case HudResource.Reputation: return s.Reputation.HasValue ? "Reputation " + s.Reputation.Value + " of 100" : "Reputation unavailable";
                case HudResource.Fans: return s.Fans.HasValue ? "Fans " + Fans(s.Fans) : "Fans unavailable";
                case HudResource.Team: return "Team " + s.TeamCount + " of " + s.TeamCapacity;
                default: throw new ArgumentOutOfRangeException(nameof(r));
            }
        }
    }

    public readonly struct ResourceChange
    {
        public readonly HudResource Resource; public readonly string Text; public readonly double Delta; public readonly bool Available;
        public ResourceChange(HudResource r, string text, double delta, bool available) { Resource = r; Text = text; Delta = delta; Available = available; }
    }

    /// <summary>
    /// Change detector between the game and the view. The view is only touched when a value really
    /// changed, which keeps UI Toolkit from re-laying-out the top bar every frame.
    /// </summary>
    public sealed class HudPresenter
    {
        ResourceSnapshot _last; bool _has;
        public static readonly HudResource[] Order = { HudResource.Cash, HudResource.Reputation, HudResource.Fans, HudResource.Team };

        /// <summary>Raised once per changed resource. On the first push every resource is reported with delta 0.</summary>
        public event Action<ResourceChange> ResourceChanged;
        public ResourceSnapshot Current => _last;
        public bool HasSnapshot => _has;

        /// <returns>number of resources that changed</returns>
        public int Push(ResourceSnapshot s)
        {
            if (_has && s.Equals(_last)) return 0;
            var prev = _last; bool hadPrev = _has;
            _last = s; _has = true;   // listeners read Current: it must already be the new snapshot
            int n = 0;
            foreach (var r in Order)
            {
                double d = hadPrev ? Delta(r, prev, s) : 0;
                bool changed = !hadPrev || d != 0 || AvailabilityChanged(r, prev, s) || (r == HudResource.Team && prev.TeamCapacity != s.TeamCapacity);
                if (!changed) continue;
                n++;
                ResourceChanged?.Invoke(new ResourceChange(r, HudFormat.Format(r, s), d, IsAvailable(r, s)));
            }
            return n;
        }

        public static bool IsAvailable(HudResource r, ResourceSnapshot s) =>
            r == HudResource.Reputation ? s.Reputation.HasValue : r == HudResource.Fans ? s.Fans.HasValue : true;

        static bool AvailabilityChanged(HudResource r, ResourceSnapshot a, ResourceSnapshot b) => IsAvailable(r, a) != IsAvailable(r, b);

        static double Delta(HudResource r, ResourceSnapshot a, ResourceSnapshot b)
        {
            switch (r)
            {
                case HudResource.Cash: return (double)((decimal)b.Cash - a.Cash);
                case HudResource.Reputation: return (b.Reputation ?? 0) - (a.Reputation ?? 0);
                case HudResource.Fans: return (b.Fans ?? 0) - (a.Fans ?? 0);
                case HudResource.Team: return b.TeamCount - a.TeamCount;
                default: return 0;
            }
        }
    }

    /// <summary>Product decision §4: no Energy, no Mood, no visible day counter in the UI.</summary>
    public static class RemovedHudPolicy
    {
        public static readonly string[] ForbiddenTokens = { "energy", "mood", "daycounter", "day-counter", "day_counter", "daylabel", "day-label" };

        /// <summary>Returns the element names / texts that violate the policy (case-insensitive).</summary>
        public static List<string> FindViolations(IEnumerable<string> namesOrTexts)
        {
            var bad = new List<string>();
            foreach (var n in namesOrTexts)
            {
                if (string.IsNullOrEmpty(n)) continue;
                var l = n.ToLowerInvariant();
                foreach (var f in ForbiddenTokens) if (l.Contains(f)) { bad.Add(n); break; }
                if (!bad.Contains(n) && LooksLikeDayCounter(l)) bad.Add(n);
            }
            return bad;
        }

        // "Day 12", "Gün 12" style labels.
        static bool LooksLikeDayCounter(string l)
        {
            foreach (var p in new[] { "day ", "gün " })
            {
                int i = l.IndexOf(p, StringComparison.Ordinal);
                if (i == 0 && l.Length > p.Length && char.IsDigit(l[p.Length])) return true;
            }
            return false;
        }
    }
}
