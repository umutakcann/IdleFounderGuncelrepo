// Portable, in-memory UI preview. No production save or economy API is referenced.
using System;
using System.Linq;

namespace IndieFounder.UI01.Demo
{
    public sealed class DemoSession
    {
        public readonly DemoWallet Wallet = new DemoWallet();
        public readonly DemoBank Bank;
        public readonly DemoTalentService Talent;
        public readonly DemoStudioIdeService Ide;
        public readonly DemoShopService Shop;
        public readonly DemoCompany Company;
        public readonly DemoInbox Inbox = new DemoInbox();
        public DemoSession(bool resumeExample = false)
        {
            Bank = new DemoBank(Wallet);
            Ide = new DemoStudioIdeService(Wallet, Bank);
            Talent = new DemoTalentService(Wallet, Bank);
            Shop = new DemoShopService(Wallet, Bank);
            Company = new DemoCompany(Wallet);
            if (resumeExample)
            {
                // A paid-up example, independent of any real player save.
                Wallet.Cash += 5000;
                Bank.Add("Seed investment", "Investment", 5000);
                Ide.StartDevelopment(new GamePlanDraft { Name = "Pixel Valley", GenreId = "sim", TopicId = "farm",
                    PlatformId = "pcm", SizeId = "s", Budget = 5000 });
                Ide.SetPhase(ProjectPhase.Development, .62f, 8280);
            }
        }

        public GoalItem[] Goals => new[] {
            new GoalItem("first", "Publish your first game", Company.GamesReleased, 1),
            new GoalItem("fans", "Reach 20,000 fans", Wallet.Fans, 20000),
            new GoalItem("hire", "Hire a new teammate", Wallet.Team - 3, 1)
        };

        // A tap advances a demo milestone. In the game this comes from the existing project simulation.
        public bool Advance()
        {
            var p = Ide.Project;
            if (p?.Phase == ProjectPhase.Development)
                Ide.SetPhase(ProjectPhase.Polishing, .90f, p.Value.SecondsRemaining * .1);
            else if (p?.Phase == ProjectPhase.Polishing)
                Ide.SetPhase(ProjectPhase.ReadyToPublish, 1, 0);
            else return false;
            return true;
        }

        public bool Trending => (Ide.GenreId == "sim" && Ide.TopicId == "farm") ||
                                (Ide.GenreId == "puzzle" && Ide.TopicId == "space");

        public ReleaseResult? Publish()
        {
            if (Ide.Project?.Phase != ProjectPhase.ReadyToPublish) return null;
            var p = Ide.Project.Value;
            // Explicit sample data, not Balance.cs. Keep the review inside the planner interval.
            var equipment = Shop.Items.Where(i => i.Owned).SelectMany(i => i.Bonuses)
                .Where(b => b.Label == "Dev Speed").Sum(b => b.Value);
            float score = 6.5f + Ide.Budget / 5000f + Math.Min(1f,
                (Trending ? .4f : 0f) + .15f * (Wallet.Team - 3) + equipment / 100f);
            score = (float)Math.Round(score, 1, MidpointRounding.AwayFromZero);
            long sales = (long)Math.Round((700 + Ide.Budget * .24 + Wallet.Fans * .025)
                * (score / 8) * (Trending ? 1.35 : 1) * (Ide.SizeId == "m" ? 1.18 : 1));
            var r = new ReleaseResult(p.Name, score, sales, sales * 4, sales / 2,
                Wallet.Reputation, Wallet.Reputation + Math.Max(1, (int)score - 4));
            // Commit before notification: closing or re-opening the result cannot pay twice.
            Ide.SetPhase(ProjectPhase.Released, 1, 0);
            Wallet.Cash += r.Revenue; Wallet.Fans += r.NewFans; Wallet.Reputation = r.ReputationAfter.Value;
            Bank.Add(r.GameName + " launch sales", "Sales", r.Revenue);
            Company.GamesReleased++; Company.LifetimeRevenue += r.Revenue;
            Company.BestReview = Math.Max(Company.BestReview ?? 0f, r.ReviewScore);
            Wallet.Level = 3 + Company.GamesReleased;
            Inbox.AddReview(Company.GamesReleased, r);
            Wallet.Changed();
            return r;
        }
    }
}
