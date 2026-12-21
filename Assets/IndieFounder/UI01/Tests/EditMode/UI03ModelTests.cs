using System.Linq;
using NUnit.Framework;

namespace IndieFounder.UI01.Tests
{
    public class TalentTests
    {
        static Candidate C(string id, int skill, long cost) => new Candidate { Id = id, Name = id, Role = "Programmer", Skill = skill, HireCost = cost, Salary = 1200 };

        [Test]
        public void HireBlockedWhenTeamFull_BeforeCashCheck()
        {
            var c = C("a", 60, 3000);
            Assert.That(TalentRules.CanHire(c, 3, 6, 12500), Is.EqualTo(HireBlock.None));
            Assert.That(TalentRules.CanHire(c, 6, 6, 0), Is.EqualTo(HireBlock.TeamFull));
            Assert.That(TalentRules.CanHire(c, 3, 6, 1000), Is.EqualTo(HireBlock.NotEnoughCash));
            Assert.That(TalentRules.Reason(HireBlock.NotEnoughCash, c, 1000), Is.EqualTo("Need $2,000 more"));
            Assert.That(TalentRules.CanHire(c, 0, 0, 99999), Is.EqualTo(HireBlock.None), "capacity below 1 is treated as 1");
        }

        [Test]
        public void SortedBySkillThenCost_AndTexts()
        {
            var s = TalentRules.Sorted(new[] { C("low", 40, 1000), C("hiExp", 80, 5000), C("hiCheap", 80, 3000), C("over", 140, 9000) });
            Assert.That(s.Select(x => x.Id), Is.EqualTo(new[] { "over", "hiCheap", "hiExp", "low" }));
            Assert.That(s[0].SkillClamped, Is.EqualTo(100));
            Assert.That(TalentRules.CtaLabel(s[1]), Is.EqualTo("Hire for $3,000"));
            Assert.That(s[1].SalaryText, Is.EqualTo("$1,200 / month"));
        }
    }

    public class BankTests
    {
        [Test]
        public void SummaryTotalsAndCategories()
        {
            var e = new[]
            {
                new LedgerEntry(1, "Pixel Valley sales", "Sales", 20960),
                new LedgerEntry(2, "Dev Desk", "Office", -2000),
                new LedgerEntry(3, "Salaries", "Team", -3600),
                new LedgerEntry(4, "Studio Desk", "Office", -4500),
            };
            var s = Ledger.Summarize(e);
            Assert.That(s.Income, Is.EqualTo(20960));
            Assert.That(s.Expenses, Is.EqualTo(-10100));
            Assert.That(s.NetText, Is.EqualTo("+$10,860"));
            Assert.That(s.ExpensesText, Is.EqualTo("-$10,100"));
            Assert.That(s.ByCategory.First(), Is.EqualTo(("Office", -6500L)));
            Assert.That(Ledger.Recent(e, 2).Select(x => x.Order), Is.EqualTo(new long[] { 4, 3 }));
            Assert.That(e[0].AmountText, Is.EqualTo("+$20,960"));
        }

        [Test]
        public void EmptyLedger_IsZero()
        {
            var s = Ledger.Summarize(null);
            Assert.That(s.Net, Is.EqualTo(0));
            Assert.That(s.ByCategory, Is.Empty);
        }
    }

    public class InboxTests
    {
        [Test]
        public void UnreadFirstThenNewest_AndUnreadCount()
        {
            var ms = new[]
            {
                new InboxMessage { Id = "old-read", Read = true, Order = 1 },
                new InboxMessage { Id = "new-read", Read = true, Order = 5 },
                new InboxMessage { Id = "old-unread", Read = false, Order = 2 },
                new InboxMessage { Id = "new-unread", Read = false, Order = 4 },
            };
            Assert.That(InboxModel.Sorted(ms).Select(m => m.Id), Is.EqualTo(new[] { "new-unread", "old-unread", "new-read", "old-read" }));
            Assert.That(InboxModel.Unread(ms), Is.EqualTo(2));
        }

        [Test]
        public void PreviewTruncatesWithEllipsis_AndKindHasTextTag()
        {
            Assert.That(InboxModel.Preview("short"), Is.EqualTo("short"));
            var p = InboxModel.Preview(new string('a', 100), 20);
            Assert.That(p.Length, Is.EqualTo(20)); Assert.That(p.EndsWith("…"));
            Assert.That(InboxModel.Tag(MessageKind.Offer), Is.EqualTo("Offer"));
        }
    }

    public class CompanyAndMenuTests
    {
        [Test]
        public void CompanyRows_UseHudFormatting_AndDashForMissing()
        {
            var o = new CompanyOverview("Mighthawk Studios", 4, 1, null, 20960, new ResourceSnapshot(12500, null, 14320, 3, 6));
            var rows = o.Rows.ToDictionary(r => r.Label, r => r.Value);
            Assert.That(rows["Best review"], Is.EqualTo("—"));
            Assert.That(rows["Reputation"], Is.EqualTo("—"));
            Assert.That(rows["Team"], Is.EqualTo("3/6"));
            Assert.That(rows["Lifetime revenue"], Is.EqualTo("$20,960"));
            Assert.That(RemovedHudPolicy.FindViolations(o.Rows.Select(r => r.Label)), Is.Empty);
        }

        [Test]
        public void ContinueCard_HasNoDayCounter()
        {
            var s = new SaveSummary("Hawk Games Studio", 12500, 3);
            Assert.That(s.InfoLine, Is.EqualTo("Lv. 3 · $12,500"));
            Assert.That(RemovedHudPolicy.FindViolations(new[] { s.InfoLine, s.StudioName }), Is.Empty);
        }
    }
}
