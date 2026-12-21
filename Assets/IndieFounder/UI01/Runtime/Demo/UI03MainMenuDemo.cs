using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01.Demo
{
    /// <summary>UI-03 alone persists a demo career. UI-02 remains a disposable sandbox.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class UI03MainMenuDemo : MonoBehaviour
    {
        DemoCareerSlot _slot;
        DemoCareerLog _current;
        IFMainHud _hud;
        float _checkpoint;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
#if UNITY_6000_0_OR_NEWER
            _slot = new DemoCareerSlot(
                key => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null,
                (key, value) => { PlayerPrefs.SetString(key, value); PlayerPrefs.Save(); });
#endif
            BuildMenu(root, gameObject, this);
        }

        void OnDisable()
        {
            if (_current == null) return;
            Save();
            _current.Changed -= Save;
            _current = null;
            _hud = null;
        }

        void OnApplicationPause(bool paused) { if (paused) Save(); }
        void OnApplicationQuit() => Save();

        void Update()
        {
            if (_current == null || !_current.Session.Ide.HasActiveProject || Time.unscaledTime < _checkpoint) return;
            Save();
        }

        void Save()
        {
            if (_current == null || _slot == null || _slot.ReadOnly) return;
            _checkpoint = Time.unscaledTime + 5;
            if (_slot.Write(_current)) return;
            _hud?.Toasts.Show("Autosave stopped. Your previous demo save was kept.", ToastKind.Warning);
        }

        // Headless UI preview/test entry point never touches PlayerPrefs.
        public static IFMainMenu Build(VisualElement root, GameObject host = null) => BuildMenu(root, host, null);

        static IFMainMenu BuildMenu(VisualElement root, GameObject host, UI03MainMenuDemo owner)
        {
            IFTheme.Apply(root);
            var menu = new IFMainMenu();
            root.Add(menu);
            var slot = owner?._slot;
            var saved = slot?.Loaded;
            var wallet = saved?.Session.Wallet;
            var summary = wallet == null
                ? new SaveSummary("Mighthawk Studios · Sample", 12500, 3)
                : new SaveSummary(wallet.StudioName + (slot.ReadOnly ? " · Backup" : ""), wallet.Cash, wallet.Level);
            menu.SetSave(summary, saved == null);
#if UNITY_6000_0_OR_NEWER
            // Show the actual studio without starting a new session or writing a checkpoint.
            var office = owner == null ? null : IFOfficeView.Mount(host);
            if (office != null)
            {
                var room = saved?.Session.Workshop;
                office.SetMenuPreview(true);
                office.Refresh(room?.Expansion ?? 0, room?.Style ?? 0, wallet?.Team ?? 3, room?.Slots);
                menu.AddToClassList("if-menu--preview");
            }
#endif
            if (slot?.ReadOnly == true) menu.NewCompanyButton.Label = "New Company · Temporary";

            void OpenHud(DemoCareerLog log)
            {
                root.Clear();
                var hud = UI02DemoScreen.Build(root, host, resumed: log.Session);
                if (owner == null || slot == null) return;
                if (slot.ReadOnly)
                {
                    hud.ShowMentor("Save unavailable. Playing temporarily. Original data preserved.");
                    return;
                }
                owner._hud = hud;
                owner._current = log;
                log.Changed += owner.Save;
                owner.Save();
            }

            menu.ContinueClicked += () => OpenHud(saved ?? new DemoCareerLog(sample: true));
            var confirm = new IFConfirmationDialog();
            confirm.Setup("Replace local career?", "Starting a new company replaces your saved demo on this device.",
                "Replace career");
            confirm.Answered += yes => { if (yes) OpenHud(new DemoCareerLog()); };
            menu.NewCompanyButton.Activated += () =>
            {
                if (saved != null && !slot.ReadOnly) confirm.Show(root);
                else OpenHud(new DemoCareerLog());
            };
            var settings = new IFSettingsWindow("Indie Founder UI demo") { ThemeRoot = () => root };
            settings.style.position = Position.Absolute; settings.style.left = 600; settings.style.top = 120; settings.style.width = 1100; settings.style.height = 700;
            settings.style.display = DisplayStyle.None;
            settings.CloseRequested += () => settings.style.display = DisplayStyle.None;
            root.Add(settings);
            menu.SettingsButton.Activated += () => settings.style.display = DisplayStyle.Flex;
            return menu;
        }
    }
}
