using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01.Demo
{
    /// <summary>UI-02 demo: the full HUD with Studio IDE, Shop and the release modal on demo data.
    /// Menu: Indie Founder 3D / UI-02 / Create Screens Demo Scene. Does not touch the game save.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class UI02DemoScreen : MonoBehaviour
    {
        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            Build(root, gameObject);
        }

        public static IFMainHud Build(VisualElement root, GameObject host = null)
        {
            IFTheme.Apply(root);
            var w = new DemoWallet();
            var hud = new IFMainHud();
            root.Add(hud);

            var presenter = new HudPresenter();
            hud.ResourceBar.Bind(presenter);
            hud.ResourceBar.ReducedMotion = IFQuality.ReducedMotion;
            if (host != null) host.AddComponent<HudBinder>().Bind(w.Hud, hud.ResourceBar);
            else { presenter.Push(w.Hud.Read()); w.Hud.Changed += () => presenter.Push(w.Hud.Read()); }

            hud.SetProfile(new StudioProfile("Mighthawk Studios (Demo)", 4, 2450, 3000));
            hud.SetGoals(new[]
            {
                new GoalItem("first", "Publish your first game", 1, 1),
                new GoalItem("fans", "Reach 5,000 fans", 2340, 5000),
                new GoalItem("hire", "Hire your first employee", 0, 1),
            });
            var project = new ActiveProject("Pixel Valley", "Simulation", "PC, Mobile", ProjectPhase.Development, 0.62f, 8280);
            hud.SetActiveProject(project);

            var ide = new DemoStudioIdeService(w);
            hud.RegisterApp(FounderApp.StudioIde, () =>
            {
                var win = new IFStudioIdeWindow(ide);
                win.Started += d => { hud.Toasts.Show("Development started: " + d.Name.Trim(), ToastKind.Success); hud.Navigation.Close(); };
                return win;
            });
            var shop = new DemoShopService(w);
            hud.RegisterApp(FounderApp.Shop, () =>
            {
                var win = new IFShopWindow(shop) { ModalHost = () => hud.ModalLayer };
                win.Purchased += it => hud.Toasts.Show(it.Name + " placed in your studio", ToastKind.Success);
                win.Failed += e => hud.Toasts.Show(e, ToastKind.Error);
                return win;
            });
            // UI-03 apps
            var bank = new DemoBank(w);
            var talent = new DemoTalentService(w, bank);
            hud.RegisterApp(FounderApp.Talent, () =>
            {
                var win = new IFTalentWindow(talent) { ModalHost = () => hud.ModalLayer };
                win.Hired += c => hud.Toasts.Show(c.Name + " joined your team", ToastKind.Success);
                win.Failed += e => hud.Toasts.Show(e, ToastKind.Error);
                return win;
            });
            IFBankWindow bankWin = null;
            hud.RegisterApp(FounderApp.Bank, () => bankWin = new IFBankWindow(bank));
            var inbox = new DemoInbox();
            hud.RegisterApp(FounderApp.Inbox, () => new IFInboxWindow(inbox));
            hud.BindInboxBadge(inbox);
            var company = new DemoCompany(w);
            IFCompanyWindow companyWin = null;
            hud.RegisterApp(FounderApp.Company, () => companyWin = new IFCompanyWindow(company));
            hud.RegisterApp(FounderApp.Settings, () => new IFSettingsWindow("Indie Founder UI demo") { ThemeRoot = () => root });
            // Windows that only display data refresh when they are opened.
            hud.Navigation.Changed += (prev, cur) =>
            {
                if (cur == FounderApp.Bank) bankWin?.Rebuild();
                if (cur == FounderApp.Company) companyWin?.Rebuild();
            };
            hud.Dock.RefreshAll();

            // Project card CTA → simulated release (demo).
            var release = new IFReleaseModal();
            hud.Project.Cta.Activated += () =>
            {
                release.Set(new ReleaseResult("Pixel Valley", 8.6f, 5240, 20960, 3420, 66, 78));
                hud.ShowModal(release);
            };
            release.Continued += () =>
            {
                w.Cash += 20960; w.Fans += 3420; w.Reputation = 78; w.Changed();
                bank.Add("Pixel Valley launch sales", "Sales", 20960);
                company.GamesReleased = 1; company.BestReview = 8.6f; company.LifetimeRevenue += 20960;
                hud.SetActiveProject(new ActiveProject("Pixel Valley", "Simulation", "PC, Mobile", ProjectPhase.Released, 1, 0));
            };

            hud.ShowMentor("Welcome to your studio! Open the Studio IDE to plan your next game.");
            hud.Mentor.RegisterCallback<ClickEvent>(_ => hud.HideMentor());
            return hud;
        }
    }
}
