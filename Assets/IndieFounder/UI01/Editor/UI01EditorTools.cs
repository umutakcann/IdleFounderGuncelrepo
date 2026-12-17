using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using IndieFounder.UI01.Demo;

namespace IndieFounder.UI01.Editor
{
    public static class UI01EditorTools
    {
        const string Root = "Assets/IndieFounder/UI01";
        public const string PanelSettingsPath = Root + "/Resources/UI01/IFPanelSettings.asset";
        public const string GalleryScenePath = Root + "/Scenes/UI01_ComponentGallery.unity";

        /// <summary>PanelSettings at the design reference (2532x1170, scale with screen size, match 0.5).</summary>
        public static PanelSettings GetOrCreatePanelSettings()
        {
            var ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (ps != null) return ps;
            ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(ShapeTokens.ReferenceResolution.W, ShapeTokens.ReferenceResolution.H);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            Directory.CreateDirectory(Path.GetDirectoryName(PanelSettingsPath));
            AssetDatabase.CreateAsset(ps, PanelSettingsPath);
            AssetDatabase.SaveAssets();
            return ps;
        }

        [MenuItem("Indie Founder 3D/UI-01/Create Component Gallery Scene")]
        public static void CreateGalleryScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var go = new GameObject("UI01 Component Gallery");
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = GetOrCreatePanelSettings();
            go.AddComponent<IFSafeArea>();
            go.AddComponent<IFComponentGallery>();
            Directory.CreateDirectory(Path.GetDirectoryName(GalleryScenePath));
            EditorSceneManager.SaveScene(scene, GalleryScenePath);
            Debug.Log("[UI01] Gallery scene created: " + GalleryScenePath + " — press Play to preview all components.");
        }

        public const string ScreensScenePath = Root + "/Scenes/UI02_ScreensDemo.unity";

        [MenuItem("Indie Founder 3D/UI-02/Create Screens Demo Scene")]
        public static void CreateScreensDemoScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var go = new GameObject("UI02 Screens Demo");
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = GetOrCreatePanelSettings();
            go.AddComponent<IFSafeArea>();
            go.AddComponent<IndieFounder.UI01.Demo.UI02DemoScreen>();
            Directory.CreateDirectory(Path.GetDirectoryName(ScreensScenePath));
            EditorSceneManager.SaveScene(scene, ScreensScenePath);
            Debug.Log("[UI02] Demo scene created: " + ScreensScenePath + " — demo data only, the game save is not used.");
        }

        public const string MenuScenePath = Root + "/Scenes/UI03_MainMenuDemo.unity";

        // Explicit preview only. Never install a runtime bootstrap into the user's game.
        [MenuItem("Indie Founder 3D/Play Main Menu Demo")]
        public static void PlayMainMenuDemo()
        {
            var start = EditorSceneManager.playModeStartScene;
            if (start != null && AssetDatabase.GetAssetPath(start) != MenuScenePath)
            {
                Debug.LogError("[UI03] Play Mode başlangıç sahnesi farklı: " + AssetDatabase.GetAssetPath(start)
                    + ". Başlangıç ayarı değiştirilmedi.");
                return;
            }
            if (!OpenOrCreateMainMenu()) return;

            var scene = SceneManager.GetActiveScene();
            if (scene.path != MenuScenePath || SceneManager.sceneCount != 1)
            {
                Debug.LogError("[UI03] Demo tek etkin sahne olarak açılamadı. Play başlatılmadı.");
                return;
            }
            var menu = scene.GetRootGameObjects()
                .SelectMany(go => go.GetComponentsInChildren<UI03MainMenuDemo>())
                .FirstOrDefault(m => m.enabled && m.gameObject.activeInHierarchy);
            var doc = menu == null ? null : menu.GetComponent<UIDocument>();
            if (doc == null || !doc.enabled || doc.panelSettings == null)
            {
                Debug.LogError("[UI03] Sahnedeki UI03MainMenuDemo ve UIDocument etkin olmalı. "
                    + "UIDocument > Panel Settings alanını kontrol et. Sahnenin üzerine yazılmadı.");
                return;
            }
            if (Resources.Load<StyleSheet>(IFTheme.ResourcePath) == null ||
                Resources.Load<StyleSheet>(IFTheme.ScreensPath) == null)
            {
                Debug.LogError("[UI03] Resources/UI01 altında IFTheme.uss ve IFScreens.uss gerekli. "
                    + "Console içindeki içe aktarma hatalarını kontrol et.");
                return;
            }
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Indie Founder 3D/UI-03/Create Main Menu Demo Scene")]
        public static void CreateMainMenuDemoScene() => OpenOrCreateMainMenu();

        static bool OpenOrCreateMainMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            {
                Debug.LogError("[UI03] Play modunu durdur ve derlemenin bitmesini bekle.");
                return false;
            }
            if (SceneManager.sceneCount == 1 && SceneManager.GetActiveScene().path == MenuScenePath)
                return true;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            if (File.Exists(MenuScenePath))
            {
                EditorSceneManager.OpenScene(MenuScenePath);
                return true;
            }
            if (File.Exists(MenuScenePath + ".meta"))
            {
                Debug.LogError("[UI03] Sahne eksik ancak .meta mevcut. Önce yedeği kontrol et: " + MenuScenePath);
                return false;
            }
            if ((File.Exists(PanelSettingsPath) || File.Exists(PanelSettingsPath + ".meta")) &&
                AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath) == null)
            {
                Debug.LogError("[UI03] Panel ayarları okunamadı. Mevcut dosyalar korundu: " + PanelSettingsPath);
                return false;
            }
            var settings = GetOrCreatePanelSettings();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var go = new GameObject("UI03 Main Menu Demo");
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = settings;
            go.AddComponent<IFSafeArea>();
            go.AddComponent<UI03MainMenuDemo>();
            Directory.CreateDirectory(Path.GetDirectoryName(MenuScenePath));
            if (File.Exists(MenuScenePath) || !EditorSceneManager.SaveScene(scene, MenuScenePath))
            {
                Debug.LogError("[UI03] Demo sahnesi kaydedilemedi: " + MenuScenePath);
                return false;
            }
            Debug.Log("[UI03] Main menu demo scene created: " + MenuScenePath);
            return true;
        }

        /// <summary>Audit helper for the existing HUD: lists Energy / Mood / Day-counter references in UXML, USS and C#
        /// under Assets/IndieFounder (excluding UI01). Read-only; it changes nothing.</summary>
        [MenuItem("Indie Founder 3D/UI-01/Audit Legacy HUD (Energy, Mood, Day, duplicate Cash)")]
        public static void AuditLegacyHud()
        {
            var hits = ScanLegacyHud("Assets/IndieFounder");
            var report = "UI-01 legacy HUD audit — " + hits.Count + " hits\n" + string.Join("\n", hits);
            Directory.CreateDirectory("Docs");
            File.WriteAllText("Docs/UI01_LEGACY_HUD_SCAN.txt", report);
            Debug.Log(report);
        }

        static readonly Regex Legacy = new Regex(@"(energy|mood|\bday\s*\d|daycounter|day-counter|\bDay\b\s*\+)", RegexOptions.IgnoreCase);
        static readonly Regex CashUi = new Regex(@"(cash|money).{0,40}(label|text|chip)", RegexOptions.IgnoreCase);

        public static List<string> ScanLegacyHud(string dir)
        {
            var hits = new List<string>();
            if (!Directory.Exists(dir)) return hits;
            foreach (var f in Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories)
                         .Where(p => (p.EndsWith(".cs") || p.EndsWith(".uxml") || p.EndsWith(".uss")) && !p.Replace('\\', '/').Contains("/UI01/")))
            {
                var lines = File.ReadAllLines(f);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (Legacy.IsMatch(lines[i])) hits.Add($"{f}:{i + 1}: [legacy] {lines[i].Trim()}");
                    else if (f.EndsWith(".uxml") || f.EndsWith(".uss") || lines[i].Contains("Label") || lines[i].Contains(".text"))
                        if (CashUi.IsMatch(lines[i])) hits.Add($"{f}:{i + 1}: [cash-ui] {lines[i].Trim()}");
                }
            }
            return hits;
        }
    }
}
