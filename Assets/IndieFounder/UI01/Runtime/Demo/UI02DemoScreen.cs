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

        public static IFMainHud Build(VisualElement root, GameObject host = null, bool resumeExample = false)
        {
            IFTheme.Apply(root);
            var session = new DemoSession(resumeExample);
            var w = session.Wallet;
            var hud = new IFMainHud();
            root.Add(hud);

            var presenter = new HudPresenter();
            hud.ResourceBar.Bind(presenter);
            hud.ResourceBar.ReducedMotion = IFQuality.ReducedMotion;
            void UpdateCards()
            {
                presenter.Push(w.Hud.Read());
                hud.SetProfile(new StudioProfile(w.StudioName, w.Level, 2450, 3000));
                hud.SetGoals(session.Goals);
                hud.SetActiveProject(session.Ide.Project);
            }
            w.Hud.Changed += UpdateCards;
            UpdateCards();
            IFStudioIdeWindow planner = null;
            IFShopWindow store = null;
            IFTalentWindow team = null;
            hud.RegisterApp(FounderApp.StudioIde, () =>
            {
                var win = planner = new IFStudioIdeWindow(session.Ide);
                win.Started += d => { hud.Toasts.Show("Development started: " + d.Name.Trim(), ToastKind.Success); hud.Navigation.Close(); };
                return win;
            });

            hud.RegisterApp(FounderApp.Shop, () =>
            {
                var win = store = new IFShopWindow(session.Shop) { ModalHost = () => hud.ModalLayer };
                win.Purchased += it => hud.Toasts.Show(it.Name + " added to inventory", ToastKind.Success);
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
                if (cur == FounderApp.StudioIde) { hud.HideMentor(); planner?.Refresh(); }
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
                if (session.Advance()) { UpdateCards(); return; }
                var result = session.Publish();
                if (!result.HasValue) return;
                release.Set(result.Value);
                hud.ShowModal(release);
            };
            release.Continued += () =>
            {
                planner?.SetName("");
                hud.ShowMentor("Your review is in Inbox. Open Studio IDE to plan another game.");
            };

            hud.ShowMentor(resumeExample ? "Press Continue on Pixel Valley to finish development."
                : "Welcome to your studio! Open Studio IDE to plan your first game.");
            hud.Mentor.RegisterCallback<ClickEvent>(_ => hud.HideMentor());
            return hud;
        }
    }
}
