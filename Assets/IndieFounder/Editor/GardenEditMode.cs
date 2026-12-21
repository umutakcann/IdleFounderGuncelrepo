using UnityEditor;
using UnityEngine;
namespace IndieFounder.EditorTools {
 /// <summary>The garden is normally drawn only inside the window (stencil), which makes it hard to edit in the Scene view.
 /// Edit mode draws the whole garden everywhere. It switches itself off when you press Play, so the game always looks right.</summary>
 [InitializeOnLoad]
 public static class GardenEditMode {
  const string Menu = "Indie Founder 3D/Garden Edit Mode (show the whole garden)", Key = "IF3D_GardenEdit";
  static GardenEditMode() {
   EditorApplication.playModeStateChanged += s => {
    if (s == PlayModeStateChange.ExitingEditMode) Apply(false);
    if (s == PlayModeStateChange.EnteredEditMode) Apply(EditorPrefs.GetBool(Key, false));
   };
  }
  [MenuItem(Menu)] static void Toggle() { bool on = !EditorPrefs.GetBool(Key, false); EditorPrefs.SetBool(Key, on); Apply(on); SceneView.RepaintAll(); Debug.Log("[Garden] Edit mode " + (on ? "ON: the whole garden is visible. Turns off by itself in Play." : "OFF: garden shows only through the window.")); }
  [MenuItem(Menu, true)] static bool ToggleCheck() { UnityEditor.Menu.SetChecked(Menu, EditorPrefs.GetBool(Key, false)); return true; }
  /// <summary>Builds always ship the normal garden.</summary>
  public class BeforeBuild : UnityEditor.Build.IPreprocessBuildWithReport { public int callbackOrder => 0; public void OnPreprocessBuild(UnityEditor.Build.Reporting.BuildReport r) { EditorPrefs.SetBool(Key, false); Apply(false); AssetDatabase.SaveAssets(); } }
  static void Apply(bool on) {
   foreach (var guid in AssetDatabase.FindAssets("t:Material")) {
    var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
    if (m == null || m.shader == null || m.shader.name != "IndieFounder/GardenPortalLit") continue;
    m.SetFloat("_StencilComp", on ? (float)UnityEngine.Rendering.CompareFunction.Always : (float)UnityEngine.Rendering.CompareFunction.Equal);
   }
  }
 }
}
