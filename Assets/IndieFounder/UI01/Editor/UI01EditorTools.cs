using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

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

        [MenuItem("Indie Founder 3D/UI-03/Create Main Menu Demo Scene")]
        public static void CreateMainMenuDemoScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var go = new GameObject("UI03 Main Menu Demo");
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = GetOrCreatePanelSettings();
            go.AddComponent<IFSafeArea>();
            go.AddComponent<IndieFounder.UI01.Demo.UI03MainMenuDemo>();
            Directory.CreateDirectory(Path.GetDirectoryName(MenuScenePath));
            EditorSceneManager.SaveScene(scene, MenuScenePath);
            Debug.Log("[UI03] Main menu demo scene created: " + MenuScenePath);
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
