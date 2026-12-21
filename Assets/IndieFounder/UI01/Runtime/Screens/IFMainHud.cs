// UI-02 main HUD layout (reference images 2/3/4): brand card + resource bar on top, goals + active project on the left,
// Founder OS dock at the bottom, one app window at a time on the right. No Energy / Mood / day counter, no Cash in the dock.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    /// <summary>Window chrome shared by all Founder OS apps.</summary>
    [UxmlElement]
    public partial class IFWindow : VisualElement
    {
        readonly Label _title = new Label(), _subtitle = new Label();
        readonly VisualElement _icon = new VisualElement();
        public readonly VisualElement Body = new VisualElement();
        public readonly IFIconButton CloseButton = new IFIconButton("Close", ButtonVariant.Tertiary, null);
        public event Action CloseRequested;

        [UxmlAttribute] public string Title { get => _title.text; set => _title.text = value; }
        [UxmlAttribute] public string Subtitle { get => _subtitle.text; set => _subtitle.text = value; }

        public IFWindow() : this("Window", "") { }

        public IFWindow(string title, string subtitle, string iconKey = null)
        {
            AddToClassList("if-panel"); AddToClassList("if-window");
            var header = new VisualElement(); header.AddToClassList("if-window__header");
            _icon.AddToClassList("if-window__icon"); if (iconKey != null) _icon.AddToClassList("if-icon--" + iconKey);
            if (iconKey != null) IFVectorIcon.Attach(_icon, IFVectorIcon.FromKey(iconKey), 42);
            var titles = new VisualElement(); titles.AddToClassList("if-window__titles");
            _title.AddToClassList("if-text-h2"); _subtitle.AddToClassList("if-text-body-small"); _subtitle.AddToClassList("if-text-secondary");
            titles.Add(_title); titles.Add(_subtitle);
            CloseButton.Add(new IFVectorIcon(IFVectorIcon.Shape.Close));
            CloseButton.Activated += () => CloseRequested?.Invoke();
            header.Add(_icon); header.Add(titles); header.Add(CloseButton);
            Body.AddToClassList("if-window__body");
            Add(header); Add(Body);
            Title = title; Subtitle = subtitle;
        }
    }

    public interface IProfileSource { StudioProfile Read(); }
    public interface IGoalsSource { IReadOnlyList<GoalItem> Read(); }
    public interface IActiveProjectSource { ActiveProject? Read(); }

    [UxmlElement]
    public partial class IFBrandCard : VisualElement
    {
        readonly Label _name = new Label(), _level = new Label(), _xp = new Label();
        readonly IFProgressBar _bar = new IFProgressBar { Xp = true };
        public IFBrandCard()
        {
            name = "if-brand-card"; AddToClassList("if-panel"); AddToClassList("if-brand");
            var logo = new VisualElement(); logo.AddToClassList("if-brand__logo");
            IFVectorIcon.Attach(logo, IFVectorIcon.Shape.Hawk, 62);
            var col = new VisualElement(); col.AddToClassList("if-brand__col");
            var title = new Label("Indie Founder"); title.AddToClassList("if-text-h3");
            _name.AddToClassList("if-text-body-small"); _name.AddToClassList("if-text-secondary");
            var row = new VisualElement(); row.AddToClassList("if-brand__xp-row");
            _level.AddToClassList("if-brand__level"); _xp.AddToClassList("if-text-caption"); _xp.AddToClassList("if-text-mono");
            _bar.AddToClassList("if-brand__bar");
            row.Add(_level); row.Add(_bar); row.Add(_xp);
            col.Add(title); col.Add(_name); col.Add(row);
            Add(logo); Add(col);
        }
        public void Set(StudioProfile p) { _name.text = p.StudioName; _level.text = p.LevelText; _xp.text = p.XpText; _bar.Value = p.XpFraction; }
    }

    [UxmlElement]
    public partial class IFGoalsPanel : VisualElement
    {
        readonly VisualElement _list = new VisualElement();
        public IFGoalsPanel()
        {
            name = "if-goals"; AddToClassList("if-panel"); AddToClassList("if-goals");
            var h = new Label("Main Goals"); h.AddToClassList("if-text-h3"); Add(h); Add(_list);
        }
        public void Set(IEnumerable<GoalItem> goals)
        {
            _list.Clear();
            foreach (var g in GoalList.ForPanel(goals))
            {
                var row = new VisualElement(); row.AddToClassList("if-goal"); row.EnableInClassList("is-done", g.Done);
                var top = new VisualElement(); top.AddToClassList("if-goal__top");
                var check = new Label(g.Done ? "✓" : ""); check.AddToClassList("if-goal__check");
                var title = new Label(g.Title); title.AddToClassList("if-text-body-small"); title.AddToClassList("if-goal__title");
                var prog = new Label(g.ProgressText); prog.AddToClassList("if-text-caption"); prog.AddToClassList("if-text-mono");
                top.Add(check); top.Add(title); top.Add(prog);
                var bar = new IFProgressBar { Value = g.Fraction, Xp = !g.Done };
                row.Add(top); row.Add(bar); _list.Add(row);
            }
        }
    }

    [UxmlElement]
    public partial class IFActiveProjectCard : VisualElement
    {
        readonly Label _name = new Label(), _sub = new Label(), _phase = new Label(), _remaining = new Label(), _pct = new Label();
        readonly IFProgressBar _bar = new IFProgressBar();
        readonly VisualElement _thumb = new VisualElement();
        public readonly IFButton Cta = new IFButton("Continue", ButtonVariant.Primary);

        public IFActiveProjectCard()
        {
            name = "if-active-project"; AddToClassList("if-panel"); AddToClassList("if-project");
            var head = new Label("Active Project"); head.AddToClassList("if-text-caption");
            var row = new VisualElement(); row.AddToClassList("if-project__row");
            _thumb.AddToClassList("if-project__thumb");
            var col = new VisualElement(); col.style.flexGrow = 1;
            _name.AddToClassList("if-text-h3"); _sub.AddToClassList("if-text-caption");
            var barRow = new VisualElement(); barRow.AddToClassList("if-project__bar-row"); _bar.style.flexGrow = 1;
            _pct.AddToClassList("if-text-caption"); _pct.AddToClassList("if-text-mono");
            barRow.Add(_bar); barRow.Add(_pct);
            var meta = new VisualElement(); meta.AddToClassList("if-project__meta");
            _phase.AddToClassList("if-text-caption"); _remaining.AddToClassList("if-text-caption"); _remaining.AddToClassList("if-text-mono");
            meta.Add(_phase); meta.Add(_remaining);
            col.Add(_name); col.Add(_sub); col.Add(barRow); col.Add(meta);
            row.Add(_thumb); row.Add(col);
            Add(head); Add(row); Add(Cta);
        }

        public void SetThumbnail(Texture2D t) { if (t != null) _thumb.style.backgroundImage = new StyleBackground(t); }

        public void Set(ActiveProject? project)
        {
            style.display = project.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!project.HasValue) return;
            var p = project.Value;
            _name.text = p.Name; _sub.text = p.Subtitle; _phase.text = p.PhaseText; _remaining.text = p.RemainingText;
            _bar.Value = p.Progress; _pct.text = UiFormat.Percent(p.Progress);
            var cta = p.CtaLabel;
            Cta.style.display = cta == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (cta != null) Cta.Label = cta;
        }
    }

    /// <summary>
    /// Root layout. Apps are registered with a lazy factory (built on first open, then reused) so big panels are not
    /// created up front. Apps without a factory are shown as "Coming soon" in the dock.
    /// </summary>
    [UxmlElement]
    public partial class IFMainHud : VisualElement
    {
        public readonly IFBrandCard Brand = new IFBrandCard();
        public readonly IFResourceBar ResourceBar = new IFResourceBar();
        public readonly IFIconButton SettingsButton = new IFIconButton("Settings", ButtonVariant.Tertiary, null);
        public readonly IFGoalsPanel Goals = new IFGoalsPanel();
        public readonly IFActiveProjectCard Project = new IFActiveProjectCard();
        public readonly IFDock Dock = new IFDock();
        public readonly IFMentorBubble Mentor = new IFMentorBubble();
        public readonly IFToastHost Toasts = new IFToastHost();
        public readonly VisualElement WindowLayer = new VisualElement();
        public readonly VisualElement ModalLayer = new VisualElement();
        public FounderNavigation Navigation { get; private set; }

        readonly Dictionary<FounderApp, Func<IFWindow>> _factories = new Dictionary<FounderApp, Func<IFWindow>>();
        readonly Dictionary<FounderApp, IFWindow> _built = new Dictionary<FounderApp, IFWindow>();

        public IFMainHud()
        {
            name = "if-main-hud"; AddToClassList("if-hud"); pickingMode = PickingMode.Ignore;
            var safe = new VisualElement { name = "if-safe-area", pickingMode = PickingMode.Ignore }; safe.AddToClassList("if-hud__safe");
            var top = new VisualElement { pickingMode = PickingMode.Ignore }; top.AddToClassList("if-hud__top");
            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.AddToClassList("if-hud__top-right");
            SettingsButton.Add(new IFVectorIcon(IFVectorIcon.Shape.Gear));
            right.Add(ResourceBar); right.Add(SettingsButton);
            top.Add(Brand); top.Add(right);
            var middle = new VisualElement { pickingMode = PickingMode.Ignore }; middle.AddToClassList("if-hud__middle");
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.AddToClassList("if-hud__left");
            left.Add(Goals); left.Add(Project);
            WindowLayer.AddToClassList("if-hud__windows"); WindowLayer.pickingMode = PickingMode.Ignore;
            middle.Add(left); middle.Add(WindowLayer);
            var bottom = new VisualElement { pickingMode = PickingMode.Ignore }; bottom.AddToClassList("if-hud__bottom");
            Mentor.AddToClassList("if-hud__mentor"); Mentor.style.display = DisplayStyle.None;
            bottom.Add(Dock);
            safe.Add(top); safe.Add(middle); safe.Add(bottom); safe.Add(Mentor);
            ModalLayer.AddToClassList("if-hud__modals"); ModalLayer.pickingMode = PickingMode.Ignore;
            Add(safe); Add(Toasts); Add(ModalLayer);
            Bind(FounderNavigation.CreateDefault());
            // Settings lives on the gear, not in the dock. Same single-window rule as dock apps.
            SettingsButton.Activated += () =>
            {
                if (_factories.ContainsKey(FounderApp.Settings)) Navigation.Toggle(FounderApp.Settings);
                else Toasts.Show("Settings is coming soon");
            };
        }

        public void Bind(FounderNavigation nav)
        {
            if (Navigation != null) Navigation.Changed -= OnNav;
            Navigation = nav;
            foreach (var a in FounderNavigation.DefaultOrder)
                if (a != FounderApp.Settings && !_factories.ContainsKey(a) && nav.Get(a)?.Availability == AppAvailability.Available)
                    nav.SetAvailability(a, AppAvailability.ComingSoon);
            Dock.Bind(nav);
            nav.Changed += OnNav;
            Dock.TileResult -= OnTileResult; Dock.TileResult += OnTileResult;
        }

        public void RegisterApp(FounderApp app, Func<IFWindow> factory)
        {
            _factories[app] = factory;
            if (Navigation.Get(app)?.Availability == AppAvailability.ComingSoon) Navigation.SetAvailability(app, AppAvailability.Available);
            Dock.RefreshAll();
        }

        void OnTileResult(FounderApp app, OpenResult r)
        {
            if (r == OpenResult.ComingSoon) Toasts.Show(Navigation.Get(app).Label + " is coming soon");
            else if (r == OpenResult.Locked) Toasts.Show(Navigation.Get(app).Label + ": " + (Navigation.Get(app).LockReason ?? "Locked"), ToastKind.Warning);
        }

        void OnNav(FounderApp? prev, FounderApp? cur)
        {
            if (prev.HasValue && _built.TryGetValue(prev.Value, out var old)) old.style.display = DisplayStyle.None;
            if (!cur.HasValue) return;
            if (!_built.TryGetValue(cur.Value, out var w))
            {
                if (!_factories.TryGetValue(cur.Value, out var f)) return;
                w = f(); w.pickingMode = PickingMode.Position;
                w.CloseRequested += () => Navigation.Close();
                _built[cur.Value] = w; WindowLayer.Add(w);
            }
            w.style.display = DisplayStyle.Flex;
        }

        public void SetProfile(StudioProfile p) => Brand.Set(p);
        public void SetGoals(IEnumerable<GoalItem> g) => Goals.Set(g);
        public void SetActiveProject(ActiveProject? p) => Project.Set(p);
        public void ShowMentor(string message) { Mentor.Message = message; Mentor.style.display = DisplayStyle.Flex; }
        public void HideMentor() => Mentor.style.display = DisplayStyle.None;
        public void ShowModal(IFModal m) => m.Show(ModalLayer);
    }
}
