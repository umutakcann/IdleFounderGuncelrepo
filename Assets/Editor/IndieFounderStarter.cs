using System.IO;
using IndieFounder.UI01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Only the standalone repository has this Editor script and the root marker.
// Importing Assets/IndieFounder into another game never enables it.
namespace Mighthawk.IndieFounder.Standalone
{
    internal static class IndieFounderStarter
    {
        [InitializeOnLoadMethod]
        static void Schedule()
        {
            if (!Application.isBatchMode && File.Exists("BASLA.txt"))
                EditorApplication.delayCall += PrepareFirstScene;
        }

        static void PrepareFirstScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += PrepareFirstScene;
                return;
            }
            const string path = UI01EditorTools.MenuScenePath;
            if (File.Exists(path) || File.Exists(path + ".meta") ||
                EditorSceneManager.playModeStartScene != null || EditorBuildSettings.scenes.Length != 0 ||
                SceneManager.sceneCount != 1) return;
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded || scene.isDirty || !string.IsNullOrEmpty(scene.path)) return;
            foreach (var root in scene.GetRootGameObjects())
                if (root.GetComponent<Camera>() == null && root.GetComponent<Light>() == null) return;

            UI01EditorTools.CreateMainMenuDemoScene();
            if (!File.Exists(path) || SceneManager.GetActiveScene().path != path ||
                EditorBuildSettings.scenes.Length != 0) return;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
            Debug.Log("[Indie Founder] UI03 is ready. Press Play, then select New Company or Continue.");
        }
    }
}
