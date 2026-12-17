using System.Linq;
using NUnit.Framework;
using IndieFounder.UI01.Demo;

namespace IndieFounder.UI01.Tests
{
    public class UIIntSessionTests
    {
        static GamePlanDraft Draft(string name = "Moon Orchard", long budget = 3000) =>
            new GamePlanDraft { Name = name, GenreId = "sim", TopicId = "farm", PlatformId = "pc", SizeId = "s", Budget = budget };

        static ReleaseResult Launch(DemoSession s)
        {
            Assert.IsTrue(s.Advance());
            Assert.AreEqual(ProjectPhase.Polishing, s.Ide.Project.Value.Phase);
            Assert.IsTrue(s.Advance());
            Assert.AreEqual(ProjectPhase.ReadyToPublish, s.Ide.Project.Value.Phase);
            Assert.IsFalse(s.Advance());
            return s.Publish().Value;
        }

        [Test]
        public void NewCompanyAndExampleAreIndependent()
        {
            var a = new DemoSession();
            var b = new DemoSession(true);
            Assert.IsNull(a.Ide.Project);
            Assert.AreEqual("Pixel Valley", b.Ide.Project.Value.Name);
            Assert.AreEqual(b.Wallet.Cash, Ledger.Summarize(b.Bank.Entries).Net);
            Launch(b);
            Assert.AreEqual(12500, a.Wallet.Cash);
        }

        [Test]
        public void DeniedOrRepeatedStartDoesNotSpend()
        {
            var s = new DemoSession();
            foreach (long budget in new long[]{-1, 0, 1100, 10500})
                Assert.IsNotNull(s.Ide.StartDevelopment(Draft(budget:budget)));
            var d = Draft(); d.GenreId = "rpg";
            Assert.IsNotNull(s.Ide.StartDevelopment(d));
            Assert.IsNotNull(s.Ide.StartDevelopment(Draft(" ")));
            Assert.IsNull(s.Ide.StartDevelopment(Draft()));
            Assert.IsNotNull(s.Ide.StartDevelopment(Draft()));
            Assert.AreEqual(9500, s.Wallet.Cash);
            Assert.AreEqual(2, s.Bank.Entries.Count);
        }

        [Test]
        public void DraftIsCopiedAndPayoutHappensExactlyOnce()
        {
            var s = new DemoSession();
            var d = Draft("  Ember Bay  ");
            Assert.IsNull(s.Publish());
            Assert.IsNull(s.Ide.StartDevelopment(d));
            d.Name = "Another"; d.Budget = 500; d.TopicId = "space";
            Assert.IsNull(s.Publish()); Assert.IsTrue(s.Trending);
            var r = Launch(s);
            Assert.AreEqual("Ember Bay", r.GameName);
            Assert.AreEqual(72, r.ReputationBefore);
            Assert.AreEqual(s.Wallet.Reputation, r.ReputationAfter);
            Assert.IsNull(s.Publish());
            Assert.IsFalse(s.Advance());
            Assert.AreEqual(9500 + r.Revenue, s.Wallet.Cash);
            Assert.AreEqual(14320 + r.NewFans, s.Wallet.Fans);
            Assert.AreEqual(3, s.Bank.Entries.Count);
            Assert.AreEqual(3, InboxModel.Unread(s.Inbox.Messages));
            Assert.IsTrue(s.Goals[0].Done);
        }

        [Test]
        public void LedgerMatchesHudAfterPurchasesAndMultipleReleases()
        {
            var s = new DemoSession();
            Assert.IsNull(s.Shop.Buy("studio-desk"));
            Assert.IsNotNull(s.Shop.Buy("studio-desk"));
            Assert.IsNotNull(s.Shop.Buy("exec"));
            Assert.IsNull(s.Talent.Hire("mert"));
            Assert.IsNotNull(s.Talent.Hire("mert"));
            Assert.AreEqual(s.Talent.Employees.Count, s.Wallet.Hud.Read().TeamCount);
            Assert.IsNotNull(s.Ide.StartDevelopment(Draft(budget:6000)));
            Assert.IsNull(s.Ide.StartDevelopment(Draft()));
            var r1 = Launch(s);
            Assert.IsNull(s.Ide.StartDevelopment(Draft("Starlight", 1000)));
            var r2 = Launch(s);
            var c = s.Company.Read();
            Assert.AreEqual("Starlight", r2.GameName);
            Assert.AreEqual(2, c.GamesReleased);
            Assert.AreEqual(r1.Revenue+r2.Revenue, c.LifetimeRevenue);
            Assert.AreEqual(c.Resources.Cash, Ledger.Summarize(s.Bank.Entries).Net);
            Assert.AreEqual(r1.ReviewScore, c.BestReview);
            Assert.AreEqual(2, s.Bank.Entries.Count(e => e.Category == "Sales"));
        }

        [Test]
        public void MatchingTrendRewardsPlayersAndReputationIsBounded()
        {
            var a = new DemoSession(); var b = new DemoSession();
            var d = Draft(); a.Wallet.Reputation = 99;
            a.Ide.StartDevelopment(d); d.TopicId = "studio"; b.Ide.StartDevelopment(d);
            var r = Launch(a);
            Assert.Greater(r.Revenue, Launch(b).Revenue);
            Assert.AreEqual(100, a.Wallet.Reputation);
        }

        [Test]
        public void NotificationCannotReenterPayout()
        {
            var s = new DemoSession(true);
            int count = 0;
            s.Wallet.Hud.Changed += () => { ++count; if (count == 1) Assert.IsNull(s.Publish()); };
            Launch(s);
            Assert.AreEqual(1, count);
            Assert.AreEqual(1, s.Company.GamesReleased);
        }
    }
}
