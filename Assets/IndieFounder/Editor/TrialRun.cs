using UnityEditor;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>Plays the game from the setup wizard without touching the real save (Game.DryRun). For testing first-run flows.</summary>
 [InitializeOnLoad]
 public static class TrialRun {
  const string Key = "IF3D_TrialRun";
  static TrialRun() {
   // Statics reset on the domain reload that starts Play Mode; this constructor runs again right after it, before the scene starts.
   if (EditorApplication.isPlayingOrWillChangePlaymode && SessionState.GetBool(Key, false)) Game.DryRun = true;
   EditorApplication.playModeStateChanged += s => {
   if (s == PlayModeStateChange.ExitingEditMode) Game.DryRun = SessionState.GetBool(Key, false);
   if (s == PlayModeStateChange.EnteredEditMode) { SessionState.SetBool(Key, false); Game.DryRun = false; } }; }
  [MenuItem("Indie Founder 3D/Trial Run (fresh company, save untouched)")]
  public static void Run() { SessionState.SetBool(Key, true); Game.DryRun = true; EditorApplication.EnterPlaymode(); }
 }
}
