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
        public readonly DemoWorkshop Workshop;

        public DemoSession(bool resumeExample = false, bool career = false)
        {
            Bank = new DemoBank(Wallet);
            Wallet.Career = career;
            Talent = new DemoTalentService(Wallet, Bank);
            Shop = new DemoShopService(Wallet, Bank);
            if (career) Workshop = new DemoWorkshop(Wallet, Shop, Bank);
            Ide = new DemoStudioIdeService(Wallet, Bank, Workshop);
            Company = new DemoCompany(Wallet);
            if (resumeExample)
            {
                // A paid-up example, independent of any real player save.
                Wallet.Cash += 5000;
                Bank.Add("Seed investment", "Investment", 5000);
                Ide.StartDevelopment(new GamePlanDraft { Name = "Pixel Valley", GenreId = "sim", TopicId = "farm",
                    PlatformId = "pcm", SizeId = "s", Budget = 5000 });
                Ide.SetPhase(ProjectPhase.Development, .62f, career ? Ide.Effects.Seconds * .38 : 8280);
            }
        }

        public GoalItem[] Goals => Workshop != null && Company.GamesReleased > 0 ? new[] {
            new GoalItem("tech", "Research a technology", Workshop.Count, 1),
            new GoalItem("place", "Install equipment in Office", Workshop.Installed, 1),
            new GoalItem("expand", "Open the east wing", Workshop.Expansion, 1),
            new GoalItem("hire", "Hire a new teammate", Wallet.Team - 3, 1),
            new GoalItem("catalog", "Publish five games", Company.GamesReleased, 5),
            new GoalItem("fans", "Reach 30,000 fans", Wallet.Fans, 30000),
            new GoalItem("lab", "Complete the tech tree", Workshop.Count, DemoWorkshop.Tree.Count),
            new GoalItem("press", "Reach 100 reputation", Wallet.Reputation, 100)
        } : new[] {
            new GoalItem("first", "Publish your first game", Company.GamesReleased, 1),
            new GoalItem("fans", "Reach 20,000 fans", Wallet.Fans, 20000),
            new GoalItem("hire", "Hire a new teammate", Wallet.Team - 3, 1)
        };

        // Career mode uses real elapsed seconds. Automatic work never claims the launch payment.
        public bool Tick(double elapsed)
        {
            var project = Ide.Project;
            if (Workshop == null || !project.HasValue || double.IsNaN(elapsed) ||
                double.IsInfinity(elapsed) || elapsed <= 0) return false;
            var p = project.Value;
            if (p.Phase != ProjectPhase.Development && p.Phase != ProjectPhase.Polishing) return false;
            double remaining = Math.Max(0, p.SecondsRemaining - elapsed);
            float progress = .15f + .85f * (float)(1 - remaining / Ide.Effects.Seconds);
            var phase = remaining <= 0 ? ProjectPhase.ReadyToPublish :
                progress >= .8f ? ProjectPhase.Polishing : ProjectPhase.Development;
            Ide.SetPhase(phase, progress, remaining);
            return true;
        }

        // A tap advances a demo milestone. In the game this comes from the existing project simulation.
        public bool Advance()
        {
            if (Workshop != null) return Tick(3);
            var p = Ide.Project;
            if (p?.Phase == ProjectPhase.Development)
                Ide.SetPhase(ProjectPhase.Polishing, .90f, p.Value.SecondsRemaining * .1);
            else if (p?.Phase == ProjectPhase.Polishing)
                Ide.SetPhase(ProjectPhase.ReadyToPublish, 1, 0);
            else return false;
            return true;
        }

        public bool Trending => Workshop != null ? Ide.Effects.Trending :
            (Ide.GenreId == "sim" && Ide.TopicId == "farm") || (Ide.GenreId == "puzzle" && Ide.TopicId == "space");

        public ReleaseResult? Publish()
        {
            if (Ide.Project?.Phase != ProjectPhase.ReadyToPublish) return null;
            var p = Ide.Project.Value;
            float score = Ide.Effects.Score;
            long sales = Ide.Effects.Sales, fans = Ide.Effects.Fans;
            if (Workshop == null)
            {
                // Retain the original rules for existing WASM replay histories.
                var equipment = Shop.Items.Where(i => i.Owned).SelectMany(i => i.Bonuses)
                    .Where(b => b.Label == "Dev Speed").Sum(b => b.Value);
                score = 6.5f + Ide.Budget / 5000f + Math.Min(1f,
                    (Trending ? .4f : 0f) + .15f * (Wallet.Team - 3) + equipment / 100f);
                score = (float)Math.Round(score, 1, MidpointRounding.AwayFromZero);
                sales = (long)Math.Round((700 + Ide.Budget * .24 + Wallet.Fans * .025)
                    * (score / 8) * (Trending ? 1.35 : 1) * (Ide.SizeId == "m" ? 1.18 : 1));
                fans = sales / 2;
            }
            var r = new ReleaseResult(p.Name, score, sales, sales * 4, fans,
                Wallet.Reputation, Wallet.Reputation + Math.Max(1, (int)score - 4));
            // Commit before notification: closing or re-opening the result cannot pay twice.
            Ide.SetPhase(ProjectPhase.Released, 1, 0);
            Wallet.Cash += r.Revenue; Wallet.Fans += r.NewFans; Wallet.Reputation = r.ReputationAfter.Value;
            Bank.Add(r.GameName + " launch sales", "Sales", r.Revenue);
            Company.GamesReleased++; Company.LifetimeRevenue += r.Revenue;
            Company.BestReview = Math.Max(Company.BestReview ?? 0f, r.ReviewScore);
            Wallet.Level = 3 + Company.GamesReleased;
            Workshop?.OnRelease(Ide.GenreId, Ide.TopicId);
            Wallet.Record?.Invoke("publish");
            Inbox.AddReview(Company.GamesReleased, r);
            Wallet.Changed();
            return r;
        }
    }
}
