// Browser bridge for the shared C# demo services. Uses only the preview wallet, never a Unity save.
using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Text.Json.Serialization;
using IndieFounder.UI01;
using IndieFounder.UI01.Demo;

public record View(long Cash, int Rep, long Fans, int Team, int Cap, int Level, string Studio,
    int Games, string Best, long Revenue, string Phase, string Title, string Details, int Percent,
    string Error, List<string[]> Talent, List<string[]> Staff, List<string[]> Shop, List<string[]> Ledger,
    List<string[]> Inbox, string[] Result, string[] Estimate, string[] Genres, string[] Topics,
    string[] Platforms, string[] Sizes, long Min, long Max, long Step, int Unread);
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(View))]
internal partial class Wire : JsonSerializerContext { }

[System.Runtime.Versioning.SupportedOSPlatform("browser")]
public static partial class Bridge
{
    static DemoSession session = new();
    public static void Main() { }

    static string[] Options(IReadOnlyList<Option> src) =>
        src.Select(o => o.Id + "|" + o.Label + "|" + (o.Locked ? o.LockReason : "")).ToArray();

    [JSExport]
    public static string Run(string command, string arg, string genre, string topic, string platform, string size, int budget)
    {
        string error = "";
        string[] estimate = null;
        ReleaseResult? result = null;
        var draft = new GamePlanDraft { Name=arg, Budget=budget, GenreId=genre, TopicId=topic, PlatformId=platform, SizeId=size };
        switch(command)
        {
            case "new": session = new DemoSession(); break;
            case "sample": session = new DemoSession(true); break;
            case "read": session.Inbox.MarkRead(arg); break;
            case "plan":
                error = PlanValidator.Message(PlanValidator.Validate(draft, session.Ide));
                var e = session.Ide.Estimate(draft);
                estimate = new[]{e?.TimeText, e?.ReviewText};
                break;
            case "start": error = session.Ide.StartDevelopment(draft); break;
            case "advance": if (!session.Advance()) error="No milestone to advance."; break;
            case "publish":
                result = session.Publish();
                if (!result.HasValue) error="This project is not ready.";
                break;
            case "buy": error = session.Shop.Buy(arg); break;
            case "hire": error = session.Talent.Hire(arg); break;
            case "view": break;
            default: error="Unknown command."; break;
        }
        var w = session.Wallet;
        var c = session.Company;
        var i = session.Ide;
        var p = i.Project;
        var r = result.GetValueOrDefault();
        var snapshot = new View(w.Cash,w.Reputation,w.Fans,w.Team,w.TeamCapacity,w.Level,w.StudioName,
            c.GamesReleased,c.BestReview?.ToString("0.0"),c.LifetimeRevenue,p?.Phase.ToString() ?? "None",
            p?.Name ?? "",p?.Subtitle ?? "",(int)Math.Round(100*(p?.Progress ?? 0)), error ?? "",
            TalentRules.Sorted(session.Talent.Candidates).Select(t => new[]{t.Id,t.Name,t.Role,t.Skill.ToString(),
                t.HireCost.ToString(),t.Salary.ToString(),TalentRules.Reason(TalentRules.CanHire(t,w.Team,w.TeamCapacity,w.Cash),t,w.Cash)}).ToList(),
            session.Talent.Employees.Select(t => new[]{t.Name,t.Role}).ToList(),
            session.Shop.Items.Select(it => new[]{it.Id,it.Name,it.Category,it.Price.ToString(),it.Tier.ToString(),
                it.Owned ? "owned" : ShopCatalog.Reason(it,ShopCatalog.Availability(it,w.Cash,w.Level),w.Cash),
                string.Join(" · ",it.Bonuses.Select(b=>b.Label+" "+b.ValueText))}).ToList(),
            Ledger.Recent(session.Bank.Entries).Select(t=>new[]{t.Label,t.Category,t.Amount.ToString()}).ToList(),
            InboxModel.Sorted(session.Inbox.Messages).Select(t=>new[]{t.Id,t.Subject,t.From,t.Body,t.Read?"read":"new"}).ToList(),
            !result.HasValue ? null : new[]{r.GameName,r.ReviewText,r.SalesText,r.RevenueText,r.FansText,r.ReputationText,
               MentorLines.ForRelease(r),UiFormat.SignedCash(r.Revenue-i.Budget)}, estimate,
            Options(i.Genres),Options(i.Topics),Options(i.Platforms),Options(i.Sizes),
            i.BudgetMin,i.BudgetMax,i.BudgetStep,InboxModel.Unread(session.Inbox.Messages));
        return JsonSerializer.Serialize(snapshot,Wire.Default.View);
    }
}
