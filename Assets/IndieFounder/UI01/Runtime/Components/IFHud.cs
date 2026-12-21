// Resource bar (Cash · Reputation · Fans · Team) and Founder OS dock.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    [UxmlElement]
    public partial class IFResourceChip : VisualElement
    {
        readonly VisualElement _icon = new VisualElement();
        readonly Label _value = new Label();
        IVisualElementScheduledItem _flash;
        public HudResource Resource { get; private set; }
        public string ValueText => _value.text;

        public IFResourceChip() : this(HudResource.Cash) { }

        public IFResourceChip(HudResource r)
        {
            Resource = r;
            name = "chip-" + r.ToString().ToLowerInvariant();
            AddToClassList("if-chip");
            AddToClassList("if-chip--" + r.ToString().ToLowerInvariant());
            _icon.AddToClassList("if-chip__icon");
            _value.AddToClassList("if-chip__value");
            _value.AddToClassList("if-text-mono");
            var label = new Label(r.ToString());
            label.AddToClassList("if-text-caption");
            var numbers = new VisualElement();
            numbers.Add(label); numbers.Add(_value);
            Add(_icon); Add(numbers);
            _value.text = HudFormat.Unavailable;
        }

        public void SetIcon(Texture2D t) { if (t != null) { _icon.style.backgroundImage = new StyleBackground(t); _icon.style.backgroundColor = StyleKeyword.Null; } }

        /// <param name="animate">false for the first fill / reduced motion</param>
        public void Set(ResourceChange c, bool animate, bool full = false)
        {
            _value.text = c.Text;
            EnableInClassList("is-unavailable", !c.Available);
            EnableInClassList("is-full", full);
            tooltip = c.Available ? null : "Not available yet";
            StopFlash();
            if (!animate || c.Delta == 0) return;
            AddToClassList(c.Delta > 0 ? "is-up" : "is-down");
            _flash = schedule.Execute(() => { RemoveFromClassList("is-up"); RemoveFromClassList("is-down"); }).StartingIn(600);
        }

        internal void StopFlash()
        {
            _flash?.Pause();
            _flash = null;
            RemoveFromClassList("is-up"); RemoveFromClassList("is-down");
        }
    }

    /// <summary>Top HUD: exactly four chips in spec order. Feed it through <see cref="Bind"/>.</summary>
    [UxmlElement]
    public partial class IFResourceBar : VisualElement
    {
        readonly Dictionary<HudResource, IFResourceChip> _chips = new Dictionary<HudResource, IFResourceChip>();
        HudPresenter _presenter;
        bool _reducedMotion;
        public bool ReducedMotion
        {
            get => _reducedMotion;
            set
            {
                _reducedMotion = value;
                if (value) foreach (var c in _chips.Values) c.StopFlash();
            }
        }
        public IReadOnlyDictionary<HudResource, IFResourceChip> Chips => _chips;

        public IFResourceBar()
        {
            name = "if-resource-bar";
            AddToClassList("if-resource-bar");
            foreach (var r in HudPresenter.Order) { var c = new IFResourceChip(r); _chips[r] = c; Add(c); }
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                IFQuality.Changed -= UpdateMotion;
                IFQuality.Changed += UpdateMotion;
                UpdateMotion();
            });
            RegisterCallback<DetachFromPanelEvent>(_ => IFQuality.Changed -= UpdateMotion);
        }

        void UpdateMotion() => ReducedMotion = IFQuality.ReducedMotion;

        public void Bind(HudPresenter p)
        {
            if (_presenter != null) _presenter.ResourceChanged -= OnChanged;
            _presenter = p;
            if (p != null) p.ResourceChanged += OnChanged;
            foreach (var r in HudPresenter.Order)
            {
                if (p == null || !p.HasSnapshot)
                    _chips[r].Set(new ResourceChange(r, HudFormat.Unavailable, 0, false), false);
                else
                    OnChanged(new ResourceChange(r, HudFormat.Format(r, p.Current), 0, HudPresenter.IsAvailable(r, p.Current)));
            }
        }

        internal void Unbind(HudPresenter presenter)
        {
            if (_presenter == presenter) Bind(null);
        }

        void OnChanged(ResourceChange c)
        {
            var s = _presenter.Current;
            bool full = c.Resource == HudResource.Team && s.TeamCount >= s.TeamCapacity;
            _chips[c.Resource].Set(c, animate: !ReducedMotion, full: full);
            _chips[c.Resource].tooltip = HudFormat.AccessibleLabel(c.Resource, s);
        }
    }

    [UxmlElement]
    public partial class IFAppTile : VisualElement
    {
        readonly VisualElement _icon = new VisualElement();
        readonly Label _label = new Label();
        readonly Label _status = new Label();
        public readonly IFBadge Badge = new IFBadge();
        public FounderApp App { get; private set; }
        public event System.Action<FounderApp> Tapped;

        public IFAppTile() : this(new AppDescriptor(FounderApp.StudioIde, "Studio IDE", "code")) { }

        public IFAppTile(AppDescriptor d)
        {
            App = d.App;
            name = "tile-" + d.App;
            AddToClassList("if-app-tile");
            focusable = true;
            _icon.AddToClassList("if-app-tile__icon");
            _icon.AddToClassList("if-icon--" + d.IconKey);
            IFVectorIcon.Attach(_icon, IFVectorIcon.FromKey(d.IconKey), 36);
            _label.AddToClassList("if-app-tile__label");
            _status.AddToClassList("if-app-tile__status");
            Add(_icon); Add(_label); Add(_status); Add(Badge);
            Refresh(d, false);
            RegisterCallback<ClickEvent>(_ => Activate());
            RegisterCallback<NavigationSubmitEvent>(_ => Activate());
        }

        public void Activate() => Tapped?.Invoke(App);

        public void SetIcon(Texture2D t) { if (t != null) { _icon.Clear(); _icon.style.backgroundImage = new StyleBackground(t); } }

        public void Refresh(AppDescriptor d, bool selected)
        {
            _label.text = d.Label;
            EnableInClassList("is-selected", selected);
            EnableInClassList("is-locked", d.Availability == AppAvailability.Locked);
            EnableInClassList("is-coming-soon", d.Availability == AppAvailability.ComingSoon);
            _status.text = d.Availability == AppAvailability.Locked ? (string.IsNullOrEmpty(d.LockReason) ? "Locked" : d.LockReason)
                         : d.Availability == AppAvailability.ComingSoon ? "Coming soon" : "";
            _status.style.display = string.IsNullOrEmpty(_status.text) ? DisplayStyle.None : DisplayStyle.Flex;
            Badge.Count = d.Badge;
        }
    }

    /// <summary>Founder OS dock. Selection mirrors <see cref="FounderNavigation.OpenApp"/>; no Cash display here (it is in the HUD).</summary>
    [UxmlElement]
    public partial class IFDock : VisualElement
    {
        readonly Dictionary<FounderApp, IFAppTile> _tiles = new Dictionary<FounderApp, IFAppTile>();
        FounderNavigation _nav;
        public event System.Action<FounderApp, OpenResult> TileResult;
        public IReadOnlyDictionary<FounderApp, IFAppTile> Tiles => _tiles;

        public IFDock() { name = "if-dock"; AddToClassList("if-dock"); }

        public void Bind(FounderNavigation nav)
        {
            if (_nav != null) _nav.Changed -= OnNavChanged;
            foreach (var old in _tiles.Values) old.Tapped -= OnTileTapped;
            Clear(); _tiles.Clear();
            _nav = nav;
            if (nav == null) return;
            foreach (var d in nav.DockApps)
            {
                var t = new IFAppTile(d);
                t.Tapped += OnTileTapped;
                _tiles[d.App] = t; Add(t);
            }
            nav.Changed += OnNavChanged;
            RefreshAll();
        }

        void OnTileTapped(FounderApp app)
        {
            var result = _nav.Toggle(app);
            TileResult?.Invoke(app, result);
        }

        void OnNavChanged(FounderApp? prev, FounderApp? cur) => RefreshAll();

        public void RefreshAll()
        {
            if (_nav == null) return;
            foreach (var kv in _tiles) kv.Value.Refresh(_nav.Get(kv.Key), _nav.IsSelected(kv.Key));
        }
    }
}
