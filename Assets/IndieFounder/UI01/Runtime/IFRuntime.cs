using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01
{
    public static class IFTheme
    {
        public const string ResourcePath = "UI01/IFTheme";
        public const string ScreensPath = "UI01/IFScreens";
        static StyleSheet _sheet, _screens;

        /// <summary>Adds the design-system stylesheet and root class to an element (idempotent).</summary>
        public static void Apply(VisualElement root)
        {
            if (root == null) return;
            if (_sheet == null) _sheet = Resources.Load<StyleSheet>(ResourcePath);
            if (_sheet == null) { Debug.LogError("[UI01] IFTheme.uss not found at Resources/" + ResourcePath); return; }
            if (!root.styleSheets.Contains(_sheet)) root.styleSheets.Add(_sheet);
            if (_screens == null) _screens = Resources.Load<StyleSheet>(ScreensPath);
            if (_screens != null && !root.styleSheets.Contains(_screens)) root.styleSheets.Add(_screens);
            root.AddToClassList("if-root");
            IFQuality.ApplyTo(root);
        }
    }

    /// <summary>Low graphics (opaque panels instead of glass) and Reduced Motion. Persisted in PlayerPrefs; no save-file change.</summary>
    public static class IFQuality
    {
        const string LowKey = "if.ui.lowQuality", MotionKey = "if.ui.reducedMotion";
        public static event Action Changed;

        public static bool LowQuality
        {
            get => PlayerPrefs.GetInt(LowKey, QualitySettings.GetQualityLevel() == 0 ? 1 : 0) == 1;
            set { PlayerPrefs.SetInt(LowKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        public static bool ReducedMotion
        {
            get => PlayerPrefs.GetInt(MotionKey, 0) == 1;
            set { PlayerPrefs.SetInt(MotionKey, value ? 1 : 0); Changed?.Invoke(); }
        }

        public static void ApplyTo(VisualElement root)
        {
            root.EnableInClassList("if-quality-low", LowQuality);
            root.EnableInClassList("if-reduced-motion", ReducedMotion);
        }
    }

    /// <summary>Simple adapter: wire it from game code with lambdas, e.g. new DelegateHudSource(() => game.S.cash, ...).
    /// Pass null for a system the game does not have yet; the HUD then shows "—" instead of a fake value.</summary>
    public sealed class DelegateHudSource : IHudDataSource
    {
        readonly Func<long> _cash; readonly Func<int?> _rep; readonly Func<long?> _fans; readonly Func<int> _team, _cap;
        public event Action Changed;
        public DelegateHudSource(Func<long> cash, Func<int?> reputation, Func<long?> fans, Func<int> teamCount, Func<int> teamCapacity)
        { _cash = cash; _rep = reputation; _fans = fans; _team = teamCount; _cap = teamCapacity; }
        public ResourceSnapshot Read() => new ResourceSnapshot(_cash(), _rep?.Invoke(), _fans?.Invoke(), _team?.Invoke() ?? 1, _cap?.Invoke() ?? 1);
        /// <summary>Call from the economy when values change (purchase, payout, hire, release).</summary>
        public void NotifyChanged() => Changed?.Invoke();
    }

    /// <summary>
    /// Connects an <see cref="IHudDataSource"/> to an <see cref="IFResourceBar"/>. Event-driven: updates when the source raises
    /// Changed. For sources that cannot raise events yet, a fallback re-read runs every <see cref="fallbackInterval"/> seconds
    /// (not every frame), and the view is touched only if a value differs (HudPresenter).
    /// </summary>
    public sealed class HudBinder : MonoBehaviour
    {
        [Tooltip("Seconds between fallback reads when the source has no events. 0 = events only.")]
        public float fallbackInterval = 0.25f;

        readonly HudPresenter _presenter = new HudPresenter();
        IHudDataSource _source; IFResourceBar _bar; float _next; bool _dirty;
        public HudPresenter Presenter => _presenter;

        public void Bind(IHudDataSource source, IFResourceBar bar)
        {
            if (_source != null) _source.Changed -= MarkDirty;
            _source = source; _bar = bar;
            _bar.ReducedMotion = IFQuality.ReducedMotion;
            _bar.Bind(_presenter);
            if (_source != null) { _source.Changed += MarkDirty; Refresh(); }
        }

        void MarkDirty() => _dirty = true;   // coalesce many economy events into one UI update per frame

        public void Refresh() { if (_source != null) _presenter.Push(_source.Read()); _dirty = false; }

        void LateUpdate()
        {
            if (_source == null) return;
            if (_dirty) { Refresh(); return; }
            if (fallbackInterval > 0 && Time.unscaledTime >= _next) { _next = Time.unscaledTime + fallbackInterval; Refresh(); }
        }

        void OnDestroy() { if (_source != null) _source.Changed -= MarkDirty; }
    }

    /// <summary>Pads a UIDocument's safe-area container from Screen.safeArea, converted to panel units. Re-applies on
    /// rotation/resolution change only.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class IFSafeArea : MonoBehaviour
    {
        public string containerName = "if-safe-area";
        Rect _lastSafe; Vector2Int _lastScreen; VisualElement _target;

        void OnEnable() { _lastScreen = default; }

        void Update()
        {
            var safe = Screen.safeArea; var scr = new Vector2Int(Screen.width, Screen.height);
            if (safe == _lastSafe && scr == _lastScreen && _target != null) return;
            var root = GetComponent<UIDocument>().rootVisualElement;
            if (root == null || root.panel == null) return;
            _target = root.Q(containerName) ?? root;
            // pixels per panel unit: screen width / panel width
            float panelW = root.panel.visualTree.layout.width;
            if (float.IsNaN(panelW) || panelW <= 0) return;
            float ppu = Screen.width / panelW;
            var i = SafeAreaMath.Compute(Screen.width, Screen.height, safe.x, safe.y, safe.width, safe.height, ppu);
            _target.style.paddingLeft = i.Left; _target.style.paddingRight = i.Right;
            _target.style.paddingTop = i.Top; _target.style.paddingBottom = i.Bottom;
            _lastSafe = safe; _lastScreen = scr;
        }
    }
}
