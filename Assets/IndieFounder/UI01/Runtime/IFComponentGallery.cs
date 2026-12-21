using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    /// <summary>
    /// UI-01 component gallery: every component in every state, on the real theme. Add to a GameObject with a
    /// UIDocument (menu: Indie Founder 3D / UI-01 / Create Component Gallery Scene). Uses sample numbers only —
    /// it never reads or writes the game save.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class IFComponentGallery : MonoBehaviour
    {
        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            Build(root, gameObject);
        }

        public static VisualElement Build(VisualElement root, GameObject host = null)
        {
            IFTheme.Apply(root);
            root.style.backgroundColor = new StyleColor(Rgba.FromHex(ColorTokens.Background).ToColor());
            var safe = new VisualElement { name = "if-safe-area" }; safe.style.flexGrow = 1; root.Add(safe);
            var scroll = new ScrollView(ScrollViewMode.Vertical); scroll.style.flexGrow = 1; safe.Add(scroll);
            var c = scroll.contentContainer; c.style.paddingLeft = 32; c.style.paddingRight = 32; c.style.paddingTop = 24;

            Section(c, "Resource Bar (Cash · Reputation · Fans · Team)");
            var bar = new IFResourceBar(); bar.style.justifyContent = Justify.FlexStart; c.Add(bar);
            var demoSrc = new DelegateHudSource(() => 12500, () => 72, () => 14320, () => 3, () => 6);
            var presenter = new HudPresenter(); bar.Bind(presenter); presenter.Push(demoSrc.Read());
            var barMissing = new IFResourceBar(); barMissing.style.justifyContent = Justify.FlexStart; c.Add(barMissing);
            var p2 = new HudPresenter(); barMissing.Bind(p2); p2.Push(new ResourceSnapshot(12500, null, null, 6, 6));
            Caption(c, "Second row: Reputation/Fans system missing (shows —), team full (warning colour).");
            var bump = new IFButton("Simulate +$2,500 / -1 rep", ButtonVariant.Tertiary);
            long cash = 12500; int rep = 72;
            bump.Activated += () => { cash += 2500; rep -= 1; presenter.Push(new ResourceSnapshot(cash, rep, 14320, 3, 6)); };
            c.Add(bump);

            Section(c, "Buttons — variants");
            var row = Row(c);
            foreach (var v in ButtonStyles.AllVariants) row.Add(new IFButton(v.ToString(), v));

            Section(c, "Buttons — states (Primary)");
            row = Row(c);
            row.Add(new IFButton("Default", ButtonVariant.Primary));
            foreach (var s in ButtonStyles.SingleStates) row.Add(new IFButton(s.ToString(), ButtonVariant.Primary) { State = s });
            Section(c, "Buttons — states (Secondary / Tertiary)");
            row = Row(c);
            foreach (var s in new[] { ControlState.Selected, ControlState.Focused, ControlState.Disabled, ControlState.Locked, ControlState.Loading, ControlState.Error })
            { row.Add(new IFButton(s.ToString(), ButtonVariant.Secondary) { State = s }); row.Add(new IFButton(s.ToString(), ButtonVariant.Tertiary) { State = s }); }
            row = Row(c); row.Add(new IFIconButton("Settings", ButtonVariant.Tertiary, null)); row.Add(new IFIconButton("Close", ButtonVariant.Tertiary, null) { State = ControlState.Disabled });

            Section(c, "Progress");
            var p = new IFProgressBar { Value = 0.62f }; p.style.width = 520; c.Add(p);
            var xp = new IFProgressBar { Value = 0.48f, Xp = true }; xp.style.width = 520; xp.style.marginTop = 12; c.Add(xp);
            Caption(c, "Green = project progress, purple = XP. XP is never shown as Reputation.");

            Section(c, "Cards / Panel / Badge / Mentor");
            row = Row(c);
            var card = new IFCard(); card.Add(new Label("IFCard") { }); card.style.width = 260; row.Add(card);
            var panel = new IFPanel(); panel.Add(new Label("IFPanel (glass; opaque on Low quality)")); panel.style.width = 420; row.Add(panel);
            var badgeHolder = new IFButton("Inbox", ButtonVariant.Tertiary); var badge = new IFBadge { Count = 3 }; badgeHolder.Add(badge); row.Add(badgeHolder);
            c.Add(new IFMentorBubble { Message = "Welcome to your studio! First, let's open the Studio IDE." });

            Section(c, "Founder OS dock (Research = Coming soon, Company = Locked)");
            var nav = FounderNavigation.CreateDefault();
            nav.SetAvailability(FounderApp.Research, AppAvailability.ComingSoon);
            nav.SetAvailability(FounderApp.Company, AppAvailability.Locked, "Lv. 5");
            nav.Get(FounderApp.Inbox).Badge = 1;
            var dock = new IFDock(); dock.Bind(nav); c.Add(dock);
            nav.Open(FounderApp.StudioIde);

            Section(c, "Overlays");
            row = Row(c);
            var toasts = new IFToastHost(); root.Add(toasts);
            var t1 = new IFButton("Toast: success", ButtonVariant.Tertiary); t1.Activated += () => toasts.Show("Desk purchased", ToastKind.Success); row.Add(t1);
            var t2 = new IFButton("Toast: error", ButtonVariant.Tertiary); t2.Activated += () => toasts.Show("Not enough cash", ToastKind.Error); row.Add(t2);
            var dlg = new IFConfirmationDialog(); dlg.Setup("Buy Dev Desk?", "This spends $2,000. Dev Speed +5%.", "Purchase");
            var open = new IFButton("Open confirmation", ButtonVariant.Secondary); open.Activated += () => dlg.Show(root); row.Add(open);
            var tip = new IFTooltip(); root.Add(tip);
            var tipBtn = new IFButton("Hover for tooltip", ButtonVariant.Tertiary);
            tipBtn.RegisterCallback<PointerEnterEvent>(e => tip.ShowAt(e.position + new Vector3(12, 12), "Tooltips explain locked items."));
            tipBtn.RegisterCallback<PointerLeaveEvent>(_ => tip.Hide());
            row.Add(tipBtn);

            Section(c, "Quality / motion");
            row = Row(c);
            var low = new IFButton("Toggle Low quality", ButtonVariant.Tertiary); low.Activated += () => { IFQuality.LowQuality = !IFQuality.LowQuality; IFQuality.ApplyTo(root); }; row.Add(low);
            var rm = new IFButton("Toggle Reduced motion", ButtonVariant.Tertiary); rm.Activated += () => { IFQuality.ReducedMotion = !IFQuality.ReducedMotion; IFQuality.ApplyTo(root); }; row.Add(rm);

            Section(c, "Typography");
            foreach (var t in TypographyTokens.All) { var l = new Label($"{t.Name} — {t.Size}/{t.Weight}  $12,500"); l.AddToClassList("if-text-" + t.Name.Replace("resource-number", "body")); l.style.fontSize = t.Size; c.Add(l); }
            return root;
        }

        static void Section(VisualElement c, string title) { var l = new Label(title); l.AddToClassList("if-text-h3"); l.style.marginTop = 28; l.style.marginBottom = 8; c.Add(l); }
        static void Caption(VisualElement c, string t) { var l = new Label(t); l.AddToClassList("if-text-caption"); c.Add(l); }
        static VisualElement Row(VisualElement c) { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.flexWrap = Wrap.Wrap; r.style.alignItems = Align.Center; c.Add(r); return r; }
    }

    public static class RgbaUnityExtensions
    {
        public static Color ToColor(this Rgba c) => new Color(c.R, c.G, c.B, c.A);
    }
}
