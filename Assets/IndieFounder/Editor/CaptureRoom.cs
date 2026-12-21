using UnityEditor;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>Renders Main Camera (no IMGUI overlay) to a high-res PNG in Builds/ — used for UI mockups and store art drafts. Play Mode only.</summary>
 public static class CaptureRoom {
  [MenuItem("Indie Founder 3D/Capture Room PNG (Play Mode)")]
  public static void Capture() {
   var cam = Camera.main; if (cam == null || !Application.isPlaying) { Debug.LogWarning("[Capture] Enter Play Mode first."); return; }
   System.IO.Directory.CreateDirectory("Builds");
   foreach (var size in new[] { 3.6f, 5.2f }) {
    int w = 2560, h = 1440; var rt = new RenderTexture(w, h, 24) { antiAliasing = 8 };
    float old = cam.orthographicSize; var oldT = cam.targetTexture; cam.orthographicSize = size; cam.targetTexture = rt; cam.Render();
    RenderTexture.active = rt; var tex = new Texture2D(w, h, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
    cam.targetTexture = oldT; cam.orthographicSize = old; RenderTexture.active = null;
    var path = "Builds/room_" + size.ToString("0.0").Replace('.', '_') + ".png"; System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
    Object.DestroyImmediate(tex); rt.Release(); Object.DestroyImmediate(rt); Debug.Log("[Capture] saved " + path);
   }
  }
 }
}
