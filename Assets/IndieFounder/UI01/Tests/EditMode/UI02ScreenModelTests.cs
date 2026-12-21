using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace IndieFounder.UI01.Tests
{
    /// <summary>Configurable fake used only by tests.</summary>
    sealed class FakeIde : IStudioIdeService
    {
        public IReadOnlyList<Option> Genres { get; set; } = new[] { new Option("sim", "Simulation"), new Option("rpg", "RPG", true, "Lv. 6") };
        public IReadOnlyList<Option> Topics { get; set; } = new[] { new Option("studio", "Gaming Studio") };
        public IReadOnlyList<Option> Platforms { get; set; } = new[] { new Option("pcm", "PC & Mobile") };
        public IReadOnlyList<Option> Sizes { get; set; } = new[] { new Option("m", "Medium") };
        public long BudgetMin { get; set; } = 1000;
        public long BudgetMax { get; set; } = 10000;
        public long BudgetStep { get; set; } = 500;
        public long Cash { get; set; } = 12500;
        public bool HasActiveProject { get; set; }
        public PlanEstimate? Estimate(GamePlanDraft d) => null;
        public string StartDevelopment(GamePlanDraft d) => null;
    }

    public class UiFormatTests
    {
        [TestCase(0, "0s")] [TestCase(45, "45s")] [TestCase(59.2, "1m")] [TestCase(720, "12m")]
        [TestCase(8280, "2h 18m")] [TestCase(7200, "2h")] [TestCase(273600, "3d 4h")]
        public void Duration(double s, string expected) => Assert.That(UiFormat.Duration(s), Is.EqualTo(expected));

        [Test]
        public void SignedAndProgress()
        {
            Assert.That(UiFormat.Signed(3420), Is.EqualTo("+3,420"));
            Assert.That(UiFormat.Signed(-150), Is.EqualTo("-150"));
            Assert.That(UiFormat.SignedCash(-8500), Is.EqualTo("-$8,500"));
            Assert.That(UiFormat.Progress(2340, 5000), Is.EqualTo("2,340 / 5,000"));
            Assert.That(UiFormat.Percent(0.629f), Is.EqualTo("62%"));
        }
    }

    public class ProfileAndGoalTests
    {
        [Test]
        public void Xp_IsSeparateFromReputation_AndClamped()
        {
            var p = new StudioProfile("Mighthawk Studios", 4, 2450, 3000);
            Assert.That(p.LevelText, Is.EqualTo("Lv. 4"));
            Assert.That(p.XpText, Is.EqualTo("2,450 / 3,000 XP"));
            Assert.That(p.XpFraction, Is.EqualTo(2450f / 3000f).Within(1e-5));
            Assert.That(new StudioProfile("", 0, 9000, 0).XpFraction, Is.EqualTo(1f));
        }

        [Test]
        public void GoalsPanel_OpenGoalsFirst_MaxThree()
        {
            var goals = new[] { new GoalItem("a", "Publish your first game", 1, 1), new GoalItem("b", "Reach 5,000 fans", 2340, 5000),
                                new GoalItem("c", "Hire your first employee", 0, 1), new GoalItem("d", "Reach 80 Reputation", 78, 80) };
            var panel = GoalList.ForPanel(goals);
            Assert.That(panel.Select(g => g.Id), Is.EqualTo(new[] { "b", "c", "d" }));
            Assert.That(goals[0].Done && !goals[1].Done);
            Assert.That(goals[1].ProgressText, Is.EqualTo("2,340 / 5,000"));
        }

        [Test]
        public void ActiveProject_CtaFollowsPhase_AndShowsDurationNotDay()
        {
            var dev = new ActiveProject("Pixel Valley", "Simulation", "PC, Mobile", ProjectPhase.Development, 0.62f, 8280);
            Assert.That(dev.CtaLabel, Is.EqualTo("Continue"));
            Assert.That(dev.RemainingText, Is.EqualTo("~ 2h 18m"));
            Assert.That(dev.Subtitle, Is.EqualTo("Simulation · PC, Mobile"));
            Assert.That(RemovedHudPolicy.FindViolations(new[] { dev.RemainingText, dev.PhaseText }), Is.Empty);
            Assert.That(new ActiveProject("X", "Sim", "", ProjectPhase.ReadyToPublish, 1, 0).CtaLabel, Is.EqualTo("Publish"));
            Assert.That(new ActiveProject("X", "Sim", "", ProjectPhase.Released, 1, 0).CtaLabel, Is.Null);
        }
    }

    public class PlannerTests
    {
        static GamePlanDraft Valid() => new GamePlanDraft { Name = "Cyber Workshop", GenreId = "sim", TopicId = "studio", PlatformId = "pcm", SizeId = "m", Budget = 5000 };

        [Test] public void ValidDraft_Passes() => Assert.That(PlanValidator.Validate(Valid(), new FakeIde()), Is.EqualTo(PlanIssue.None));

        [Test]
        public void EachMissingFieldIsReported()
        {
            var s = new FakeIde();
            var d = Valid(); d.Name = "   "; Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.NameMissing));
            d = Valid(); d.Name = new string('x', 31); Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.NameTooLong));
            d = Valid(); d.GenreId = null; Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.GenreMissing));
            d = Valid(); d.TopicId = "nope"; Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.TopicMissing));
            d = Valid(); d.PlatformId = null; Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.PlatformMissing));
            d = Valid(); d.SizeId = null; Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.SizeMissing));
        }

        [Test]
        public void LockedOption_BudgetRange_Cash_AndActiveProject()
        {
            var s = new FakeIde();
            var d = Valid(); d.GenreId = "rpg"; Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.OptionLocked));
            d = Valid(); d.Budget = 500; Assert.That(PlanValidator.Validate(d, s), Is.EqualTo(PlanIssue.BudgetOutOfRange));
            s.Cash = 4000; Assert.That(PlanValidator.Validate(Valid(), s), Is.EqualTo(PlanIssue.NotEnoughCash));
            s.HasActiveProject = true; Assert.That(PlanValidator.Validate(Valid(), s), Is.EqualTo(PlanIssue.ProjectAlreadyActive));
            foreach (PlanIssue i in System.Enum.GetValues(typeof(PlanIssue)))
                if (i != PlanIssue.None) Assert.That(PlanValidator.Message(i), Is.Not.Empty, i.ToString());
        }

        [TestCase(5123, 5000)] [TestCase(5300, 5500)] [TestCase(-10, 1000)] [TestCase(99999, 10000)]
        public void BudgetSnapsToStepAndRange(double raw, long expected) =>
            Assert.That(PlanValidator.SnapBudget(raw, 1000, 10000, 500), Is.EqualTo(expected));

        [Test]
        public void NameCounterAndEstimateText()
        {
            Assert.That(Valid().NameCounter, Is.EqualTo("14 / 30"));
            var e = new PlanEstimate(259200, 8.5f, 7.5f);
            Assert.That(e.TimeText, Is.EqualTo("~ 3d"));
            Assert.That(e.ReviewText, Is.EqualTo("7.5 – 8.5"));
        }
    }

    public class ShopTests
    {
        static List<ShopItem> Items() => new List<ShopItem>
        {
            new ShopItem { Id = "desk", Name = "Dev Desk", Category = "Desks", Tier = ItemTier.Basic, Price = 2000, SortOrder = 1 },
            new ShopItem { Id = "studio", Name = "Studio Desk", Category = "Desks", Tier = ItemTier.Good, Price = 4500, SortOrder = 2 },
            new ShopItem { Id = "pro", Name = "Pro Dev Station", Category = "Desks", Tier = ItemTier.Premium, Price = 9000, SortOrder = 3 },
            new ShopItem { Id = "exec", Name = "Executive Desk", Category = "Desks", Tier = ItemTier.Premium, Price = 15000, RequiredLevel = 12, SortOrder = 4 },
            new ShopItem { Id = "chair", Name = "Gaming Chair", Category = "Chairs", Tier = ItemTier.Good, Price = 2400, SortOrder = 5 },
        };

        [Test]
        public void FilterByCategoryAndTier_AndSort()
        {
            var all = Items();
            Assert.That(ShopCatalog.Filter(all, "Desks", null, ShopSort.Recommended).Select(i => i.Id), Is.EqualTo(new[] { "desk", "studio", "pro", "exec" }));
            Assert.That(ShopCatalog.Filter(all, "Desks", ItemTier.Premium, ShopSort.Recommended).Select(i => i.Id), Is.EqualTo(new[] { "pro", "exec" }));
            Assert.That(ShopCatalog.Filter(all, null, null, ShopSort.PriceHighLow).First().Id, Is.EqualTo("exec"));
            Assert.That(ShopCatalog.Filter(all, null, null, ShopSort.PriceLowHigh).First().Id, Is.EqualTo("desk"));
        }

        [Test]
        public void Availability_Order_OwnedThenLevelThenCash()
        {
            var it = Items();
            Assert.That(ShopCatalog.Availability(it[0], 12500, 7), Is.EqualTo(ItemAvailability.Buyable));
            Assert.That(ShopCatalog.Availability(it[2], 8000, 7), Is.EqualTo(ItemAvailability.TooExpensive));
            Assert.That(ShopCatalog.Availability(it[3], 99999, 7), Is.EqualTo(ItemAvailability.LevelLocked));
            it[0].Owned = true;
            Assert.That(ShopCatalog.Availability(it[0], 0, 1), Is.EqualTo(ItemAvailability.Owned));
        }

        [Test]
        public void CtaAndReasonTexts()
        {
            var it = Items();
            Assert.That(ShopCatalog.CtaLabel(it[2], ItemAvailability.Buyable), Is.EqualTo("Buy for $9,000"));
            Assert.That(ShopCatalog.CtaLabel(it[3], ItemAvailability.LevelLocked), Is.EqualTo("Lv. 12 required"));
            Assert.That(ShopCatalog.Reason(it[2], ItemAvailability.TooExpensive, 8000), Is.EqualTo("Need $1,000 more"));
            Assert.That(new StatBonus("Dev Speed", 25, true).ValueText, Is.EqualTo("+25%"));
            Assert.That(new StatBonus("Cost", -5, true).ValueText, Is.EqualTo("-5%"));
            Assert.That(it[2].Stars, Is.EqualTo("★★★"));
        }
    }

    public class ReleaseTests
    {
        [Test]
        public void ReleaseSummaryTexts()
        {
            var r = new ReleaseResult("Pixel Valley", 8.6f, 5240, 20960, 3420, 66, 78);
            Assert.That(r.ReviewText, Is.EqualTo("8.6"));
            Assert.That(r.Stars, Is.EqualTo(4.5f));
            Assert.That(r.SalesText, Is.EqualTo("5,240 copies"));
            Assert.That(r.RevenueText, Is.EqualTo("$20,960"));
            Assert.That(r.FansText, Is.EqualTo("+3,420"));
            Assert.That(r.ReputationText, Is.EqualTo("+12 (66 → 78)"));
        }

        [Test]
        public void MissingReputation_ShowsDash_AndScoreIsClamped()
        {
            var r = new ReleaseResult("X", 14f, 0, 0, 0, null, null);
            Assert.That(r.ReputationText, Is.EqualTo("—"));
            Assert.That(r.ReviewScore, Is.EqualTo(10f));
        }

        [TestCase(8.6f, "great")] [TestCase(6.5f, "good")] [TestCase(4.0f, "mixed")] [TestCase(2.1f, "poor")]
        public void MentorLineMatchesActualScore(float score, string tone)
        {
            var r = new ReleaseResult("X", score, 0, 0, 0, null, null);
            Assert.That(r.ReviewTone, Is.EqualTo(tone));
            if (tone != "great") Assert.That(MentorLines.ForRelease(r), Does.Not.Contain("great"));
        }
    }
}
