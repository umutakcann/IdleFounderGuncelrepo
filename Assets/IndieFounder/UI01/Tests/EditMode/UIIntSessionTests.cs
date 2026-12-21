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

        static ReleaseResult Complete(DemoSession s, GamePlanDraft draft = null)
        {
            Assert.IsNull(s.Ide.StartDevelopment(draft ?? Draft()));
            var forecast = s.Ide.Effects;
            Assert.IsTrue(s.Tick(forecast.Seconds));
            Assert.AreEqual(ProjectPhase.ReadyToPublish, s.Ide.Project.Value.Phase);
            var r = s.Publish().Value;
            Assert.AreEqual(forecast.Sales * 4, r.Revenue);
            Assert.AreEqual(forecast.Fans, r.NewFans);
            Assert.AreEqual(forecast.Score, r.ReviewScore);
            Assert.IsNull(s.Publish());
            Assert.AreEqual(Ledger.Summarize(s.Bank.Entries).Net, s.Wallet.Cash);
            return r;
        }

        [Test]
        public void ClockAdvancesToReadyAndWaitsForExplicitPublish()
        {
            var s = new DemoSession(career: true);
            Assert.IsFalse(s.Tick(20));
            Assert.IsNull(s.Ide.StartDevelopment(Draft()));
            foreach (var elapsed in new[] { -1d, 0, double.NaN, double.PositiveInfinity })
                Assert.IsFalse(s.Tick(elapsed));
            Assert.IsTrue(s.Advance());
            Assert.AreEqual(17d, s.Ide.Project.Value.SecondsRemaining);
            Assert.IsTrue(s.Tick(14));
            Assert.AreEqual(ProjectPhase.Polishing, s.Ide.Project.Value.Phase);
            Assert.IsNull(s.Publish());
            Assert.IsTrue(s.Tick(3600));
            Assert.IsFalse(s.Tick(60));
            Assert.AreEqual(9500, s.Wallet.Cash);
            Assert.AreEqual(0, s.Workshop.Insight);
            Assert.IsTrue(s.Publish().HasValue);
            Assert.IsNull(s.Publish());
            Assert.AreEqual(2, s.Workshop.Insight);
        }

        [Test]
        public void BuyOncePlaceSwapStoreAndValidateEveryDestination()
        {
            var s = new DemoSession(career: true);
            var w = s.Workshop;
            Assert.IsNotNull(w.Place(2, 0));
            Assert.IsNull(s.Shop.Buy("server"));
            Assert.IsNotNull(s.Shop.Buy("server"));
            Assert.IsNull(s.Shop.Buy("camera"));
            var cash = s.Wallet.Cash;
            Assert.IsNotNull(w.Place(-1, 0));
            Assert.IsNotNull(w.Place(3, 0));
            Assert.IsNotNull(w.Place(2, -1));
            Assert.IsNotNull(w.Place(2, 2));
            Assert.IsNull(w.Place(2, 0));
            Assert.IsNotNull(w.Place(1, 0));
            Assert.IsNull(w.Place(1, 1));
            Assert.IsNull(w.Place(2, 1));
            var snapshot = w.Slots;
            snapshot[0] = 99;
            CollectionAssert.AreEqual(new[] {1, 2, -1}, w.Slots);
            Assert.IsNotNull(w.Place(2, 1));
            Assert.IsNull(w.Store(1));
            Assert.IsNotNull(w.Store(1));
            Assert.IsNull(w.Place(2, 1));
            Assert.AreEqual(cash, s.Wallet.Cash);
            Assert.AreEqual(3, s.Bank.Entries.Count);
        }

        [Test]
        public void ExpansionCostsOnceAndUnlocksThirdSlotAndAnotherSeat()
        {
            var s = new DemoSession(career: true);
            var w = s.Workshop;
            Assert.IsNotNull(w.Expand());
            Assert.IsNotNull(w.Decorate(3));
            Assert.IsNull(w.Decorate(2));
            Assert.AreEqual(2, w.Style);
            Complete(s);
            Assert.IsNotNull(w.Expand());
            Complete(s);
            var before = s.Wallet.Cash;
            Assert.IsNull(w.Expand());
            Assert.IsNotNull(w.Expand());
            Assert.AreEqual(before - DemoWorkshop.ExpansionCost, s.Wallet.Cash);
            Assert.AreEqual(7, s.Talent.TeamCapacity);
            Assert.AreEqual(3, w.Capacity);
            Assert.IsNull(s.Shop.Buy("arcade"));
            var baseScore = w.Forecast(Draft()).Score;
            Assert.IsNull(w.Place(0, 2));
            Assert.AreEqual(baseScore + .5f, w.Forecast(Draft()).Score, .001f);
            Assert.AreEqual(Ledger.Summarize(s.Bank.Entries).Net, s.Wallet.Cash);
        }

        [Test]
        public void StationEffectsOnlyApplyWhenInstalledAndNeverChangeAnActiveBuild()
        {
            var s = new DemoSession(career: true);
            var w = s.Workshop;
            var d = Draft();
            var before = w.Forecast(d);
            Assert.IsNull(s.Shop.Buy("camera"));
            Assert.IsNull(s.Shop.Buy("server"));
            Assert.AreEqual(before.Fans, w.Forecast(d).Fans);
            Assert.AreEqual(before.Seconds, w.Forecast(d).Seconds);
            Assert.IsNull(w.Place(1, 0));
            Assert.IsNull(w.Place(2, 1));
            Assert.IsNull(s.Ide.StartDevelopment(d));
            Assert.Greater(s.Ide.Effects.Fans, before.Fans);
            Assert.AreEqual(15d, s.Ide.Effects.Seconds);
            Assert.IsNull(w.Store(0));
            Assert.IsNull(w.Store(1));
            Assert.AreEqual(20d, w.Forecast(d).Seconds);
            Assert.IsTrue(s.Tick(15));
            Assert.AreEqual(s.Ide.Effects.Fans, s.Publish().Value.NewFans);
        }

        [Test]
        public void ResearchHasDependenciesSpendsOnceAndImprovesTheNextPlan()
        {
            var s = new DemoSession(career: true);
            var w = s.Workshop;
            Assert.IsNotNull(w.Research("bogus"));
            Assert.IsNotNull(w.Research("ci"));
            Complete(s);
            Assert.IsNull(w.Research("ci"));
            Assert.IsNotNull(w.Research("ci"));
            Assert.AreEqual(0, w.Insight);
            Assert.AreEqual(16, w.Forecast(Draft()).Seconds);
            Complete(s); Complete(s);
            Assert.IsNotNull(w.Research("qa"));
            Assert.IsNotNull(w.Research("story"));
            Assert.IsTrue(s.Ide.Sizes.Single(o => o.Id == "l").Locked);
            Assert.IsNull(w.Research("scale"));
            Assert.IsFalse(s.Ide.Sizes.Single(o => o.Id == "l").Locked);
            Complete(s);
            var before = w.Forecast(Draft()).Fans;
            Assert.IsNull(w.Research("community"));
            Assert.Greater(w.Forecast(Draft()).Fans, before);
            Complete(s);
            Assert.IsNull(w.Research("story"));
            var d = Draft(); d.SizeId = "l"; d.GenreId = "rpg"; d.TopicId = "studio";
            Complete(s, d);
            Complete(s);
            var rating = w.Forecast(d).Score;
            Assert.IsNull(w.Research("qa"));
            Assert.AreEqual(rating + .4f, w.Forecast(d).Score, .001f);
            Complete(s); Complete(s); Complete(s);
            var units = w.Forecast(d).Sales;
            Assert.IsNull(w.Research("global"));
            Assert.Greater(w.Forecast(d).Sales, units);
            Assert.AreEqual(6, w.Count);
            Assert.AreEqual(1, w.Insight);
            Assert.AreEqual(10, s.Company.GamesReleased);
        }

        [Test]
        public void CareerCannotSpendItsLastGameBudgetAtTheShopOrOnStaff()
        {
            var s = new DemoSession(career: true);
            Assert.IsNull(s.Shop.Buy("pro-station"));
            Assert.IsNotNull(s.Talent.Hire("ayse"));
            Assert.IsNotNull(s.Shop.Buy("server"));
            Assert.IsNull(s.Talent.Hire("mert"));
            Assert.AreEqual(1000, s.Wallet.Cash);
            for (var i = 0; i < 8; i++)
            {
                Complete(s, Draft(budget: 1000));
                Assert.GreaterOrEqual(s.Wallet.Cash, 1000);
            }
        }

        [Test]
        public void RepeatPitchReducesDemandAndPlatformChoiceChangesFanGrowth()
        {
            var s = new DemoSession(career: true);
            var d = Draft();
            var pc = s.Workshop.Forecast(d);
            d.PlatformId = "mobile";
            var mobile = s.Workshop.Forecast(d);
            Assert.Greater(pc.Sales, mobile.Sales);
            Assert.Greater(mobile.Fans, pc.Fans);
            Complete(s, d);
            Assert.IsTrue(s.Workshop.Forecast(d).Repeat);
            Assert.Less(s.Workshop.Forecast(d).Sales, mobile.Sales);
            d.TopicId = "space";
            Assert.IsFalse(s.Workshop.Forecast(d).Repeat);
        }

        static DemoCareerLog Reload(DemoCareerLog original)
        {
            Assert.IsTrue(DemoCareerLog.TryLoad(original.Encode(), out var replay));
            Assert.AreEqual(original.Session.Wallet.Cash, replay.Session.Wallet.Cash);
            Assert.AreEqual(original.Session.Wallet.Fans, replay.Session.Wallet.Fans);
            Assert.AreEqual(original.Session.Company.GamesReleased, replay.Session.Company.GamesReleased);
            Assert.AreEqual(original.Session.Company.LifetimeRevenue, replay.Session.Company.LifetimeRevenue);
            Assert.AreEqual(replay.Session.Wallet.Cash, Ledger.Summarize(replay.Session.Bank.Entries).Net);
            return replay;
        }

        [Test]
        public void LocalCareerRoundtripRestoresFrozenProjectEffectsAndNoDuplicatePayout()
        {
            var log = new DemoCareerLog();
            var s = log.Session;
            Assert.IsNull(s.Ide.StartDevelopment(Draft("Oyun | : ; 🎮")));
            Assert.IsTrue(s.Tick(6.5));
            Assert.IsNull(s.Shop.Buy("server"));
            Assert.IsNull(s.Workshop.Place(2, 0));
            Assert.IsNull(s.Talent.Hire("ayse"));
            s.Inbox.MarkRead("m3");
            var loaded = Reload(log);
            var other = loaded.Session;
            Assert.AreEqual("Oyun | : ; 🎮", other.Ide.Project.Value.Name);
            Assert.AreEqual(13.5, other.Ide.Project.Value.SecondsRemaining, .001);
            Assert.AreEqual(20, other.Ide.Effects.Seconds);
            Assert.AreEqual(4, other.Wallet.Team);
            Assert.AreEqual(1, InboxModel.Unread(other.Inbox.Messages));
            Assert.IsNull(other.Publish());
            Assert.IsTrue(other.Tick(14));
            var ready = Reload(loaded);
            Assert.AreEqual(ProjectPhase.ReadyToPublish, ready.Session.Ide.Project.Value.Phase);
            Assert.IsNotNull(ready.Session.Publish());
            var paid = Reload(ready);
            Assert.IsNull(paid.Session.Publish());
            Assert.AreEqual(1, paid.Session.Bank.Entries.Count(x => x.Category == "Sales"));
            Assert.AreEqual(15, paid.Session.Workshop.Forecast(Draft()).Seconds);
        }

        [Test]
        public void LocalCareerRestoresResearchExpansionSlotsAndInbox()
        {
            var log = new DemoCareerLog();
            var s = log.Session;
            Complete(s); Complete(s);
            Assert.IsNull(s.Workshop.Expand());
            Assert.IsNull(s.Workshop.Research("ci"));
            Assert.IsNull(s.Shop.Buy("camera"));
            Assert.IsNull(s.Workshop.Place(1, 1));
            Assert.IsNull(s.Workshop.Store(1));
            Assert.IsNull(s.Workshop.Place(1, 2));
            Assert.IsNull(s.Workshop.Decorate(2));
            s.Inbox.MarkRead("review-2");
            var loaded = Reload(log).Session;
            Assert.AreEqual(2, loaded.Workshop.Insight);
            Assert.IsTrue(loaded.Workshop.Has("ci"));
            Assert.AreEqual(2, loaded.Workshop.Style);
            Assert.AreEqual(3, loaded.Workshop.Capacity);
            CollectionAssert.AreEqual(new[] {-1, -1, 1}, loaded.Workshop.Slots);
            Assert.IsTrue(loaded.Inbox.Messages.Single(x => x.Id == "review-2").Read);
            Assert.AreEqual(7, loaded.Wallet.TeamCapacity);
        }

        [Test]
        public void SampleCareerRestoresAndOnlySuccessfulCommandsTriggerAutosave()
        {
            var log = new DemoCareerLog(sample: true);
            int saves = 0;
            log.Changed += () => { saves++; Reload(log); };
            var s = log.Session;
            Assert.IsNotNull(s.Ide.StartDevelopment(Draft()));
            Assert.IsNull(s.Publish());
            Assert.IsNull(s.Shop.Buy("camera"));
            Assert.IsNotNull(s.Shop.Buy("camera"));
            Assert.AreEqual(1, saves);
            Assert.AreEqual("Pixel Valley", Reload(log).Session.Ide.Project.Value.Name);
            Assert.IsTrue(s.Tick(60));
            Assert.IsNotNull(s.Publish());
            Assert.IsNull(s.Publish());
            Assert.AreEqual(2, saves);
        }

        [Test]
        public void LocalCareerCorruptionAndUnsupportedRecordsNeverOverwritePlayerData()
        {
            var log = new DemoCareerLog();
            var raw = log.Encode();
            foreach (var value in new[] {null, "", raw.Substring(1), raw + ";publish",
                raw.Replace("IFC1", "IFC2"), raw.Replace("12500", "99999"), new string('x', 240001)})
                Assert.IsFalse(DemoCareerLog.TryLoad(value, out _));
            var corrupt = new DemoCareerSlot(k => k == DemoCareerSlot.Key ? "damaged" : raw,
                (k, v) => Assert.Fail("No write allowed"));
            Assert.IsTrue(corrupt.ReadOnly);
            Assert.IsNotNull(corrupt.Loaded);
            Assert.IsFalse(corrupt.Write(log));
            var unavailable = new DemoCareerSlot(k => throw new System.IO.IOException(), (k,v) => { });
            Assert.IsTrue(unavailable.ReadOnly);
        }

        [Test]
        public void CareerSlotMaintainsPriorCheckpointAndRejectsStaleWriter()
        {
            var store = new System.Collections.Generic.Dictionary<string, string> { ["game"] = "keep" };
            DemoCareerSlot Open() => new DemoCareerSlot(k => store.TryGetValue(k, out var v) ? v : null, (k,v) => store[k] = v);
            var slot = Open();
            var stale = Open();
            var log = new DemoCareerLog();
            string first = log.Encode();
            Assert.IsTrue(slot.Write(log));
            Assert.IsNull(log.Session.Ide.StartDevelopment(Draft()));
            Assert.IsTrue(slot.Write(log));
            Assert.AreEqual(first, store[DemoCareerSlot.BackupKey]);
            Assert.IsFalse(stale.Write(new DemoCareerLog()));
            Assert.IsTrue(stale.ReadOnly);
            Assert.AreEqual(log.Session.Wallet.Cash, Open().Loaded.Session.Wallet.Cash);
            Assert.AreEqual("keep", store["game"]);
        }
    }
}
