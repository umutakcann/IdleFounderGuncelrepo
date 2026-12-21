// UI-03 screen logic: Talent, Bank, Inbox, Company, Main Menu. Data only comes from the game through the interfaces.
// No new mechanics (no loans, no paid speed-ups, no energy).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace IndieFounder.UI01
{
    // ---------------------------------------------------------------- Talent
    public sealed class Candidate
    {
        public string Id, Name, Role; public int Skill; public long HireCost, Salary; public string SalaryPeriod = "month";
        public int SkillClamped => Math.Max(0, Math.Min(100, Skill));
        public string SalaryText => HudFormat.Cash(Salary) + " / " + SalaryPeriod;
    }

    public sealed class Employee
    {
        public string Id, Name, Role; public int Skill;
    }

    /// <summary>Employees and TeamCapacity must use the same counting as the HUD Team chip (e.g. founder included),
    /// so the Talent window and the top bar never disagree.</summary>
    public interface ITalentService
    {
        IReadOnlyList<Candidate> Candidates { get; }
        IReadOnlyList<Employee> Employees { get; }
        int TeamCapacity { get; }
        long Cash { get; }
        /// <returns>null on success, otherwise a player-facing reason</returns>
        string Hire(string candidateId);
    }

    public enum HireBlock { None, TeamFull, NotEnoughCash }

    public static class TalentRules
    {
        public static HireBlock CanHire(Candidate c, int employees, int capacity, long cash)
        {
            if (employees >= Math.Max(1, capacity)) return HireBlock.TeamFull;
            if (cash < c.HireCost) return HireBlock.NotEnoughCash;
            return HireBlock.None;
        }

        public static string Reason(HireBlock b, Candidate c, long cash) =>
            b == HireBlock.TeamFull ? "Team is full. Expand your office to hire more."
          : b == HireBlock.NotEnoughCash ? "Need " + HudFormat.Cash(c.HireCost - cash) + " more" : "";

        public static string CtaLabel(Candidate c) => "Hire for " + HudFormat.Cash(c.HireCost);

        /// <summary>Best first: skill desc, then cheaper hire cost, then name.</summary>
        public static List<Candidate> Sorted(IEnumerable<Candidate> cs) =>
            (cs ?? Enumerable.Empty<Candidate>()).OrderByDescending(c => c.SkillClamped).ThenBy(c => c.HireCost).ThenBy(c => c.Name, StringComparer.Ordinal).ToList();
    }

    // ---------------------------------------------------------------- Bank (read-only ledger)
    public readonly struct LedgerEntry
    {
        public readonly long Order; public readonly string Label, Category; public readonly long Amount;
        public LedgerEntry(long order, string label, string category, long amount) { Order = order; Label = label; Category = category ?? "Other"; Amount = amount; }
        public string AmountText => UiFormat.SignedCash(Amount);
        public bool IsIncome => Amount > 0;
    }

    public interface IBankSource
    {
        long Cash { get; }
        IReadOnlyList<LedgerEntry> Entries { get; }
    }

    public readonly struct BankSummary
    {
        public readonly long Income, Expenses, Net;
        public readonly IReadOnlyList<(string Category, long Amount)> ByCategory;
        public BankSummary(long income, long expenses, IReadOnlyList<(string, long)> byCat) { Income = income; Expenses = expenses; Net = income + expenses; ByCategory = byCat; }
        public string IncomeText => HudFormat.Cash(Income);
        public string ExpensesText => UiFormat.SignedCash(Expenses);
        public string NetText => UiFormat.SignedCash(Net);
    }

    public static class Ledger
    {
        public static BankSummary Summarize(IEnumerable<LedgerEntry> entries)
        {
            var list = (entries ?? Enumerable.Empty<LedgerEntry>()).ToList();
            long inc = list.Where(e => e.Amount > 0).Sum(e => e.Amount);
            long exp = list.Where(e => e.Amount < 0).Sum(e => e.Amount);
            var cats = list.GroupBy(e => e.Category).Select(g => (g.Key, g.Sum(e => e.Amount)))
                           .OrderBy(t => t.Item2).ThenBy(t => t.Key, StringComparer.Ordinal).ToList();   // biggest expense first
            return new BankSummary(inc, exp, cats);
        }

        /// <summary>Newest first, at most <paramref name="max"/>.</summary>
        public static List<LedgerEntry> Recent(IEnumerable<LedgerEntry> entries, int max = 50) =>
            (entries ?? Enumerable.Empty<LedgerEntry>()).OrderByDescending(e => e.Order).Take(max).ToList();
    }

    // ---------------------------------------------------------------- Inbox
    public enum MessageKind { Info, Offer, Review, Warning }

    public sealed class InboxMessage
    {
        public string Id, From, Subject, Body; public bool Read; public long Order; public MessageKind Kind;
    }

    public interface IInboxService
    {
        IReadOnlyList<InboxMessage> Messages { get; }
        void MarkRead(string id);
        event Action Changed;
    }

    public static class InboxModel
    {
        public static int Unread(IEnumerable<InboxMessage> ms) => (ms ?? Enumerable.Empty<InboxMessage>()).Count(m => !m.Read);

        /// <summary>Unread first, then newest.</summary>
        public static List<InboxMessage> Sorted(IEnumerable<InboxMessage> ms) =>
            (ms ?? Enumerable.Empty<InboxMessage>()).OrderBy(m => m.Read ? 1 : 0).ThenByDescending(m => m.Order).ToList();

        /// <summary>Text tag so the kind is not conveyed by colour only.</summary>
        public static string Tag(MessageKind k) => k == MessageKind.Offer ? "Offer" : k == MessageKind.Review ? "Review" : k == MessageKind.Warning ? "Warning" : "Info";

        public static string Preview(string body, int max = 80)
        {
            var b = (body ?? "").Replace('\n', ' ').Trim();
            return b.Length <= max ? b : b.Substring(0, max - 1).TrimEnd() + "…";
        }
    }

    // ---------------------------------------------------------------- Company
    public readonly struct CompanyOverview
    {
        public readonly string StudioName; public readonly int Level; public readonly int GamesReleased;
        public readonly float? BestReview; public readonly long LifetimeRevenue; public readonly ResourceSnapshot Resources;
        public CompanyOverview(string name, int level, int games, float? bestReview, long revenue, ResourceSnapshot res)
        { StudioName = string.IsNullOrWhiteSpace(name) ? "My Studio" : name; Level = Math.Max(1, level); GamesReleased = Math.Max(0, games); BestReview = bestReview; LifetimeRevenue = Math.Max(0, revenue); Resources = res; }

        public IReadOnlyList<(string Label, string Value)> Rows => new List<(string, string)>
        {
            ("Level", "Lv. " + Level),
            ("Games released", GamesReleased.ToString(CultureInfo.InvariantCulture)),
            ("Best review", BestReview.HasValue ? Math.Max(0, Math.Min(10, BestReview.Value)).ToString("0.0", CultureInfo.InvariantCulture) + " / 10" : HudFormat.Unavailable),
            ("Lifetime revenue", HudFormat.Cash(LifetimeRevenue)),
            ("Cash", HudFormat.Cash(Resources.Cash)),
            ("Reputation", HudFormat.Reputation(Resources.Reputation)),
            ("Fans", HudFormat.Fans(Resources.Fans)),
            ("Team", HudFormat.Team(Resources.TeamCount, Resources.TeamCapacity)),
        };
    }

    // ---------------------------------------------------------------- Main menu
    public readonly struct SaveSummary
    {
        public readonly string StudioName; public readonly long Cash; public readonly int Level;
        public SaveSummary(string name, long cash, int level) { StudioName = string.IsNullOrWhiteSpace(name) ? "My Studio" : name; Cash = cash; Level = Math.Max(1, level); }
        /// <summary>Continue card info. Deliberately no day/calendar (product decision §4).</summary>
        public string InfoLine => "Lv. " + Level + " · " + HudFormat.Cash(Cash);
    }

    public interface IMainMenuService
    {
        SaveSummary? CurrentSave { get; }
        void Continue();
        void NewCompany();
        void OpenSettings();
    }
}
