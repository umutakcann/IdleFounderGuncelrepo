using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace IndieFounder.ThreeD {
 /// <summary>Roadmap §5 graphics profiles (Low / High / Ultra). Uses only per-camera and per-scene switches so nothing is written back
 /// into the URP asset or ProjectSettings (safe in the editor, same code path on PC, Android and iOS).
 /// Stored in PlayerPrefs "IF3D.profile". Default: Low on phones, High elsewhere.</summary>
 public static class GraphicsProfile {
  public static readonly string[] Names = { "Low", "High", "Ultra" };
  public static readonly string[] Hints = { "30 FPS · no shadows · MSAA 2x · battery saver", "60 FPS · shadows · MSAA 4x", "60+ FPS · soft shadows · MSAA 4x · sharp shadows" };
  /// <summary>Quality level per profile (created by Indie Founder 3D ▸ Setup Graphics Profiles).</summary>
  static readonly string[] Levels = { "Mobile", "PC", "Ultra" };
  const string Key = "IF3D.profile";
  public static int Current {
   get => Mathf.Clamp(PlayerPrefs.GetInt(Key, Application.isMobilePlatform ? 0 : 1), 0, Names.Length - 1);
   set { PlayerPrefs.SetInt(Key, Mathf.Clamp(value, 0, Names.Length - 1)); PlayerPrefs.Save(); Apply(); }
  }
  public static void Apply() {
   int p = GameSettings.Optimize ? 0 : Current; // S13 optimize mode forces the cheapest profile
   int lvl = System.Array.IndexOf(QualitySettings.names, Levels[p]);
   if (lvl < 0 && p == 2) lvl = System.Array.IndexOf(QualitySettings.names, "PC");
   if (lvl >= 0 && lvl != QualitySettings.GetQualityLevel()) QualitySettings.SetQualityLevel(lvl, true);
   QualitySettings.vSyncCount = 0;
   Application.targetFrameRate = p == 0 ? 30 : (p == 1 ? 60 : (Application.isMobilePlatform ? 60 : 120));
   QualitySettings.lodBias = p == 0 ? .7f : (p == 1 ? 1f : 1.6f);
   foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) {
    var d = cam.GetComponent<UniversalAdditionalCameraData>(); if (d == null) continue;
    d.renderShadows = p > 0;
    cam.allowMSAA = true;
    // Every level gets MSAA from its URP asset (2x / 4x / 4x), which keeps edges smooth without blurring. FXAA / SMAA + post-FX were removed: they made the picture blurry.
    d.antialiasing = AntialiasingMode.None;
    d.renderPostProcessing = false;
   }
   // sun shadows are always soft (hard ones showed stair-step edges); on Low the camera does not draw shadows at all
   foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) l.shadows = l.type == LightType.Directional ? LightShadows.Soft : (p == 2 ? LightShadows.Soft : LightShadows.None);
   foreach (var life in Object.FindObjectsByType<RoomLife>(FindObjectsSortMode.None)) life.SetDetail(p > 0);
  }
 }
}
