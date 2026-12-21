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

        public static IFMainHud Build(VisualElement root, GameObject host = null, bool resumeExample = false, DemoSession resumed = null)
        {
            IFTheme.Apply(root);
            var session = resumed ?? new DemoSession(resumeExample, career: true);
            var workshop = session.Workshop;
#if UNITY_6000_0_OR_NEWER
            var office = host == null ? null : IFOfficeView.Mount(host);
            if (office != null) office.SetMenuPreview(false);
#endif
            var w = session.Wallet;
            var hud = new IFMainHud();
            root.Add(hud);

            var presenter = new HudPresenter();
            hud.ResourceBar.Bind(presenter);
            hud.ResourceBar.ReducedMotion = IFQuality.ReducedMotion;
            void UpdateProject()
            {
                var p = session.Ide.Project;
                hud.SetActiveProject(p);
                int xp = session.Ide.HasActiveProject ? (int)(100 * p.Value.Progress) : 0;
                hud.SetProfile(new StudioProfile(w.StudioName, w.Level, xp, 100));
                if (p?.Phase == ProjectPhase.Development || p?.Phase == ProjectPhase.Polishing)
                    hud.Project.Cta.Label = "Contribute   −3s";
            }
            void UpdateCards()
            {
                presenter.Push(w.Hud.Read());
                hud.SetGoals(session.Goals);
                UpdateProject();
#if UNITY_6000_0_OR_NEWER
                if (office != null) office.Refresh(workshop.Expansion, workshop.Style, w.Team, workshop.Slots);
#endif
            }
            w.Hud.Changed += UpdateCards;
            UpdateCards();
#if UNITY_6000_0_OR_NEWER
            // UI Toolkit pauses this task automatically when the HUD is detached.
            double last = Time.unscaledTimeAsDouble;
            hud.schedule.Execute(() =>
            {
                double now = Time.unscaledTimeAsDouble;
                if (session.Tick(now - last)) UpdateProject();
                last = now;
            }).Every(200);
#endif
            IFWorkshopWindow officeApp = null, researchApp = null;
            hud.RegisterApp(FounderApp.Office, () => officeApp = new IFWorkshopWindow(session, hud, false));
            hud.RegisterApp(FounderApp.Research, () => researchApp = new IFWorkshopWindow(session, hud, true));
            IFStudioIdeWindow planner = null;
            IFShopWindow store = null;
            IFTalentWindow team = null;
            hud.RegisterApp(FounderApp.StudioIde, () =>
            {
                var win = planner = new IFStudioIdeWindow(session.Ide, workshop.MarketReadout);
                win.Started += d => { hud.Toasts.Show("Development started: " + d.Name.Trim(), ToastKind.Success); hud.Navigation.Close(); };
                return win;
            });

            hud.RegisterApp(FounderApp.Shop, () =>
            {
                var win = store = new IFShopWindow(session.Shop) { ModalHost = () => hud.ModalLayer };
                win.Purchased += it => hud.Toasts.Show(it.Name + (it.Id == "arcade" || it.Id == "camera" || it.Id == "server"
                    ? " ready. Place it in Office." : " added to inventory"), ToastKind.Success);
                win.Failed += e => hud.Toasts.Show(e, ToastKind.Error);
                return win;
            });
            // UI-03 apps

            hud.RegisterApp(FounderApp.Talent, () =>
            {
                var win = team = new IFTalentWindow(session.Talent) { ModalHost = () => hud.ModalLayer };
                win.Hired += c => hud.Toasts.Show(c.Name + " joined your team", ToastKind.Success);
                win.Failed += e => hud.Toasts.Show(e, ToastKind.Error);
                return win;
            });
            IFBankWindow bankWin = null;
            hud.RegisterApp(FounderApp.Bank, () => bankWin = new IFBankWindow(session.Bank));
            var inbox = session.Inbox;
            hud.RegisterApp(FounderApp.Inbox, () => new IFInboxWindow(inbox));
            hud.BindInboxBadge(inbox);
            var company = session.Company;
            IFCompanyWindow companyWin = null;
            hud.RegisterApp(FounderApp.Company, () => companyWin = new IFCompanyWindow(company));
            hud.RegisterApp(FounderApp.Settings, () => new IFSettingsWindow("Indie Founder UI demo") { ThemeRoot = () => root });
            // Windows that only display data refresh when they are opened.
            hud.Navigation.Changed += (prev, cur) =>
            {
                if (cur.HasValue) hud.HideMentor();
                if (cur == FounderApp.StudioIde) planner?.Refresh();
                if (cur == FounderApp.Office) officeApp?.Rebuild();
                if (cur == FounderApp.Research) researchApp?.Rebuild();
                if (cur == FounderApp.Shop) store?.RefreshSelection();
                if (cur == FounderApp.Talent) team?.Rebuild();
                if (cur == FounderApp.Bank) bankWin?.Rebuild();
                if (cur == FounderApp.Company) companyWin?.Rebuild();
            };
            hud.Dock.RefreshAll();

            var release = new IFReleaseModal();
            hud.Project.Cta.Activated += () =>
            {
                hud.Navigation.Close();
                hud.HideMentor();
                if (session.Advance()) { UpdateProject(); return; }
                var result = session.Publish();
                if (!result.HasValue) return;
                release.Set(result.Value, result.Value.Revenue - session.Ide.Budget, DemoWorkshop.PointsPerRelease);
                hud.ShowModal(release);
            };
            release.Continued += () =>
            {
                planner?.SetName("");
                hud.ShowMentor("+" + DemoWorkshop.PointsPerRelease +
                    " RP. Unlock a tool in Research or place equipment in Office.");
            };

            hud.ShowMentor(resumed != null && resumed.Ide.HasActiveProject
                ? resumed.Ide.Project.Value.Phase == ProjectPhase.ReadyToPublish
                    ? "Your game is ready. Publish to collect your sales."
                    : "Continue developing your game or contribute to finish sooner."
                : resumed != null && resumed.Company.GamesReleased > 0
                    ? "Welcome back! Check Research or plan another game in Studio IDE."
                : resumeExample ? "Pixel Valley is in development. Contribute to finish it sooner."
                : "Welcome to your studio! Open Studio IDE to plan your first game.");
            hud.Mentor.RegisterCallback<ClickEvent>(_ => hud.HideMentor());
            return hud;
        }
    }
}
