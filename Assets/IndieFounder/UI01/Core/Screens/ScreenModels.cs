// UI-02 screen logic (engine-independent). The game supplies data through the *Source/*Service
// interfaces; nothing here invents economy values.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace IndieFounder.UI01
{
    public static class UiFormat
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>Signed grouped number: +3,420 · -150 · 0</summary>
        public static string Signed(long v) => (v > 0 ? "+" : v < 0 ? "-" : "") + Math.Abs(v).ToString("#,0", Inv);

        public static string SignedCash(long v) => (v > 0 ? "+" : v < 0 ? "-" : "") + "$" + Math.Abs(v).ToString("#,0", Inv);

        /// <summary>Duration of in-game work, e.g. "45s", "12m", "2h 18m", "3d 4h". This is a duration, not a calendar/day counter.</summary>
        public static string Duration(double seconds)
        {
            if (double.IsNaN(seconds) || seconds < 0) seconds = 0;
            long s = (long)Math.Ceiling(seconds);
            if (s < 60) return s + "s";
            long m = s / 60; if (m < 60) return m + "m";
            long h = m / 60, mm = m % 60; if (h < 24) return mm == 0 ? h + "h" : h + "h " + mm + "m";
            long d = h / 24, hh = h % 24; return hh == 0 ? d + "d" : d + "d " + hh + "h";
        }

        public static string Progress(long current, long target) =>
            Math.Max(0, current).ToString("#,0", Inv) + " / " + Math.Max(0, target).ToString("#,0", Inv);

        public static string Percent(float fraction) => ((int)Math.Floor(Clamp01(fraction) * 100)).ToString(Inv) + "%";

        public static float Clamp01(float f) => float.IsNaN(f) ? 0 : f < 0 ? 0 : f > 1 ? 1 : f;
    }

    // ---------------------------------------------------------------- Profile / XP
    public readonly struct StudioProfile
    {
        public readonly string StudioName; public readonly int Level; public readonly long Xp, XpForNext;
        public StudioProfile(string name, int level, long xp, long xpForNext)
        { StudioName = string.IsNullOrWhiteSpace(name) ? "My Studio" : name; Level = Math.Max(1, level); Xp = Math.Max(0, xp); XpForNext = Math.Max(1, xpForNext); }
        public float XpFraction => UiFormat.Clamp01((float)Xp / XpForNext);
        public string LevelText => "Lv. " + Level;
        public string XpText => UiFormat.Progress(Math.Min(Xp, XpForNext), XpForNext) + " XP";
    }

    // ---------------------------------------------------------------- Goals
    public readonly struct GoalItem
    {
        public readonly string Id, Title; public readonly long Current, Target;
        public GoalItem(string id, string title, long current, long target) { Id = id; Title = title; Target = Math.Max(1, target); Current = Math.Max(0, current); }
        public bool Done => Current >= Target;
        public float Fraction => UiFormat.Clamp01((float)Current / Target);
        public string ProgressText => UiFormat.Progress(Math.Min(Current, Target), Target);
    }

    public static class GoalList
    {
        /// <summary>Panel shows at most <paramref name="max"/> goals: open goals first (in given order), then completed ones.</summary>
        public static List<GoalItem> ForPanel(IEnumerable<GoalItem> goals, int max = 3) =>
            (goals ?? Enumerable.Empty<GoalItem>()).Select((g, i) => (g, i)).OrderBy(t => t.g.Done ? 1 : 0).ThenBy(t => t.i).Take(max).Select(t => t.g).ToList();
    }

    // ---------------------------------------------------------------- Active project
    public enum ProjectPhase { None, Development, Polishing, ReadyToPublish, Released }

    public readonly struct ActiveProject
    {
        public readonly string Name, Genre, Platforms; public readonly ProjectPhase Phase; public readonly float Progress; public readonly double SecondsRemaining;
        public ActiveProject(string name, string genre, string platforms, ProjectPhase phase, float progress, double secondsRemaining)
        { Name = name; Genre = genre; Platforms = platforms; Phase = phase; Progress = UiFormat.Clamp01(progress); SecondsRemaining = Math.Max(0, secondsRemaining); }
        public string Subtitle => string.IsNullOrEmpty(Platforms) ? Genre : Genre + " · " + Platforms;
        public string PhaseText => Phase == ProjectPhase.Development ? "Development" : Phase == ProjectPhase.Polishing ? "Polishing"
                                 : Phase == ProjectPhase.ReadyToPublish ? "Ready to publish" : Phase == ProjectPhase.Released ? "Released" : "";
        public string RemainingText => Phase == ProjectPhase.Development || Phase == ProjectPhase.Polishing ? "~ " + UiFormat.Duration(SecondsRemaining) : "";
        /// <summary>Primary CTA for the card, or null when the card should not offer one.</summary>
        public string CtaLabel => Phase == ProjectPhase.ReadyToPublish ? "Publish" : Phase == ProjectPhase.Development || Phase == ProjectPhase.Polishing ? "Continue" : null;
    }

    // ---------------------------------------------------------------- Studio IDE: New Game Planner
    public sealed class Option
    {
        public readonly string Id, Label; public readonly bool Locked; public readonly string LockReason;
        public Option(string id, string label, bool locked = false, string lockReason = null) { Id = id; Label = label; Locked = locked; LockReason = lockReason; }
        public override string ToString() => Label;
    }

    public sealed class GamePlanDraft
    {
        public const int MaxNameLength = 30;
        public string Name = "";
        public string GenreId, TopicId, PlatformId, SizeId;
        public long Budget;
        public string NameCounter => Math.Min((Name ?? "").Length, MaxNameLength) + " / " + MaxNameLength;
    }

    public readonly struct PlanEstimate
    {
        public readonly double Seconds; public readonly float ReviewMin, ReviewMax;
        public PlanEstimate(double seconds, float reviewMin, float reviewMax) { Seconds = seconds; ReviewMin = Math.Min(reviewMin, reviewMax); ReviewMax = Math.Max(reviewMin, reviewMax); }
        public string TimeText => "~ " + UiFormat.Duration(Seconds);
        public string ReviewText => ReviewMin.ToString("0.0", CultureInfo.InvariantCulture) + " – " + ReviewMax.ToString("0.0", CultureInfo.InvariantCulture);
    }

    public enum PlanIssue { None, NameMissing, NameTooLong, GenreMissing, TopicMissing, PlatformMissing, SizeMissing, OptionLocked, BudgetOutOfRange, NotEnoughCash, ProjectAlreadyActive }

    /// <summary>The game implements this; the planner only reads options/estimates and asks to start.</summary>
    public interface IStudioIdeService
    {
        IReadOnlyList<Option> Genres { get; }
        IReadOnlyList<Option> Topics { get; }
        IReadOnlyList<Option> Platforms { get; }
        IReadOnlyList<Option> Sizes { get; }
        long BudgetMin { get; }
        long BudgetMax { get; }
        long BudgetStep { get; }
        long Cash { get; }
        bool HasActiveProject { get; }
        /// <summary>null when the game cannot estimate yet (UI shows "—" rather than guessing).</summary>
        PlanEstimate? Estimate(GamePlanDraft draft);
        /// <returns>null on success, otherwise a player-facing reason</returns>
        string StartDevelopment(GamePlanDraft draft);
    }

    public static class PlanValidator
    {
        public static PlanIssue Validate(GamePlanDraft d, IStudioIdeService s)
        {
            if (s.HasActiveProject) return PlanIssue.ProjectAlreadyActive;
            var name = (d.Name ?? "").Trim();
            if (name.Length == 0) return PlanIssue.NameMissing;
            if (name.Length > GamePlanDraft.MaxNameLength) return PlanIssue.NameTooLong;
            if (!Pick(s.Genres, d.GenreId, out var g)) return PlanIssue.GenreMissing;
            if (!Pick(s.Topics, d.TopicId, out var t)) return PlanIssue.TopicMissing;
            if (!Pick(s.Platforms, d.PlatformId, out var p)) return PlanIssue.PlatformMissing;
            if (!Pick(s.Sizes, d.SizeId, out var z)) return PlanIssue.SizeMissing;
            if (g.Locked || t.Locked || p.Locked || z.Locked) return PlanIssue.OptionLocked;
            if (d.Budget < s.BudgetMin || d.Budget > s.BudgetMax) return PlanIssue.BudgetOutOfRange;
            if (d.Budget > s.Cash) return PlanIssue.NotEnoughCash;
            return PlanIssue.None;
        }

        static bool Pick(IReadOnlyList<Option> opts, string id, out Option o)
        {
            o = id == null || opts == null ? null : opts.FirstOrDefault(x => x.Id == id);
            return o != null;
        }

        public static string Message(PlanIssue i)
        {
            switch (i)
            {
                case PlanIssue.None: return "";
                case PlanIssue.NameMissing: return "Give your game a name.";
                case PlanIssue.NameTooLong: return "Name can be at most " + GamePlanDraft.MaxNameLength + " characters.";
                case PlanIssue.GenreMissing: return "Choose a genre.";
                case PlanIssue.TopicMissing: return "Choose a topic.";
                case PlanIssue.PlatformMissing: return "Choose a platform.";
                case PlanIssue.SizeMissing: return "Choose a size.";
                case PlanIssue.OptionLocked: return "One of the choices is still locked.";
                case PlanIssue.BudgetOutOfRange: return "Budget is outside the allowed range.";
                case PlanIssue.NotEnoughCash: return "Not enough cash for this budget.";
                case PlanIssue.ProjectAlreadyActive: return "Finish your current game first.";
                default: return "";
            }
        }

        /// <summary>Snap a slider value to the service's step and range.</summary>
        public static long SnapBudget(double raw, long min, long max, long step)
        {
            if (max < min) max = min;
            step = Math.Max(1, step);
            long v = min + (long)Math.Round((Math.Max(min, Math.Min(max, raw)) - min) / step) * step;
            return Math.Min(max, v);
        }
    }

    // ---------------------------------------------------------------- Shop / Office Store
    public enum ItemTier { Basic = 1, Good = 2, Premium = 3 }
    public enum ShopSort { Recommended, PriceLowHigh, PriceHighLow, Name }
    public enum ItemAvailability { Buyable, TooExpensive, LevelLocked, Owned }

    public readonly struct StatBonus
    {
        public readonly string Label; public readonly float Value; public readonly bool Percent;
        public StatBonus(string label, float value, bool percent) { Label = label; Value = value; Percent = percent; }
        public string ValueText => (Value > 0 ? "+" : Value < 0 ? "-" : "") + Math.Abs(Value).ToString("0.##", CultureInfo.InvariantCulture) + (Percent ? "%" : "");
        public bool IsPositive => Value >= 0;
    }

    public sealed class ShopItem
    {
        public string Id, Name, Description, Category; public ItemTier Tier; public long Price; public int RequiredLevel; public bool Owned;
        public int SortOrder;   // the game's "recommended" order
        public List<StatBonus> Bonuses = new List<StatBonus>();
        public string Stars => new string('★', (int)Tier);
    }

    public interface IShopService
    {
        IReadOnlyList<string> Categories { get; }
        IReadOnlyList<ShopItem> Items { get; }
        long Cash { get; }
        int Level { get; }
        /// <returns>null on success, otherwise a player-facing reason</returns>
        string Buy(string itemId);
    }

    public static class ShopCatalog
    {
        public static ItemAvailability Availability(ShopItem i, long cash, int level)
        {
            if (i.Owned) return ItemAvailability.Owned;
            if (level < i.RequiredLevel) return ItemAvailability.LevelLocked;
            if (cash < i.Price) return ItemAvailability.TooExpensive;
            return ItemAvailability.Buyable;
        }

        /// <param name="tier">null = All</param>
        public static List<ShopItem> Filter(IEnumerable<ShopItem> items, string category, ItemTier? tier, ShopSort sort)
        {
            var q = (items ?? Enumerable.Empty<ShopItem>()).Where(i => (category == null || i.Category == category) && (!tier.HasValue || i.Tier == tier.Value));
            switch (sort)
            {
                case ShopSort.PriceLowHigh: q = q.OrderBy(i => i.Price).ThenBy(i => i.Name, StringComparer.Ordinal); break;
                case ShopSort.PriceHighLow: q = q.OrderByDescending(i => i.Price).ThenBy(i => i.Name, StringComparer.Ordinal); break;
                case ShopSort.Name: q = q.OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase); break;
                default: q = q.OrderBy(i => i.SortOrder).ThenBy(i => i.Name, StringComparer.Ordinal); break;
            }
            return q.ToList();
        }

        public static string CtaLabel(ShopItem i, ItemAvailability a) =>
            a == ItemAvailability.Owned ? "Owned" : a == ItemAvailability.LevelLocked ? "Lv. " + i.RequiredLevel + " required" : "Buy for " + HudFormat.Cash(i.Price);

        public static string Reason(ShopItem i, ItemAvailability a, long cash) =>
            a == ItemAvailability.TooExpensive ? "Need " + HudFormat.Cash(i.Price - cash) + " more"
          : a == ItemAvailability.LevelLocked ? "Unlocks at Lv. " + i.RequiredLevel
          : a == ItemAvailability.Owned ? "Already in your studio" : "";
    }

    // ---------------------------------------------------------------- Game Released
    public readonly struct ReleaseResult
    {
        public readonly string GameName; public readonly float ReviewScore; public readonly long FirstSales, Revenue, NewFans;
        public readonly int? ReputationBefore, ReputationAfter;
        public ReleaseResult(string name, float review, long firstSales, long revenue, long newFans, int? repBefore, int? repAfter)
        {
            GameName = name; ReviewScore = float.IsNaN(review) ? 0 : Math.Max(0, Math.Min(10, review));
            FirstSales = Math.Max(0, firstSales); Revenue = Math.Max(0, revenue); NewFans = newFans;
            ReputationBefore = repBefore.HasValue ? HudFormat.ClampReputation(repBefore.Value) : (int?)null;
            ReputationAfter = repAfter.HasValue ? HudFormat.ClampReputation(repAfter.Value) : (int?)null;
        }

        public string ReviewText => ReviewScore.ToString("0.0", CultureInfo.InvariantCulture);
        /// <summary>Five-star display in half steps (8.6/10 → 4.5 stars).</summary>
        public float Stars => (float)(Math.Round(ReviewScore / 2f * 2, MidpointRounding.AwayFromZero) / 2);
        public string SalesText => FirstSales.ToString("#,0", CultureInfo.InvariantCulture) + " copies";
        public string RevenueText => HudFormat.Cash(Revenue);
        public string FansText => UiFormat.Signed(NewFans);
        public bool HasReputation => ReputationBefore.HasValue && ReputationAfter.HasValue;
        public string ReputationText => HasReputation
            ? UiFormat.Signed(ReputationAfter.Value - ReputationBefore.Value) + " (" + ReputationBefore.Value + " → " + ReputationAfter.Value + ")"
            : HudFormat.Unavailable;
        public string ReviewTone => ReviewScore >= 8 ? "great" : ReviewScore >= 6 ? "good" : ReviewScore >= 4 ? "mixed" : "poor";
    }

    public static class MentorLines
    {
        /// <summary>Mentor reaction picked from the real review score (never claims "great" for a poor game).</summary>
        public static string ForRelease(ReleaseResult r)
        {
            switch (r.ReviewTone)
            {
                case "great": return "Reviews are great and players are loving it! This is just the beginning.";
                case "good": return "Solid launch. Players like it — let's build on this.";
                case "mixed": return "Mixed reviews. Let's learn from the feedback for the next one.";
                default: return "A tough launch. Every studio has one — the next game will be better.";
            }
        }
    }
}
