using UnityEngine;
using UnityEngine.UIElements;

namespace IndieFounder.UI01.Demo
{
    /// <summary>Main menu demo (reference image 5, without the day counter). Continue/New Company open the UI-02 HUD demo.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class UI03MainMenuDemo : MonoBehaviour
    {
        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            Build(root);
        }

        public static IFMainMenu Build(VisualElement root)
        {
            IFTheme.Apply(root);
            var menu = new IFMainMenu();
            root.Add(menu);
            menu.SetSave(new SaveSummary("Mighthawk Studios", 12500, 3));
            void OpenHud(bool resume) { root.Clear(); UI02DemoScreen.Build(root, resumeExample: resume); }
            menu.ContinueClicked += () => OpenHud(true);
            menu.NewCompanyButton.Activated += () => OpenHud(false);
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
