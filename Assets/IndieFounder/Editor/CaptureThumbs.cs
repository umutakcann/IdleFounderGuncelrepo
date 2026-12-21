using UnityEditor;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>Renders every S06 furniture piece to a 512x512 PNG on a magenta key colour (Builds/thumbs/&lt;id&gt;.png). Works in Edit Mode.
 /// Used for shop cards and UI mockups; key out magenta (255,0,255) for transparency.</summary>
 public static class CaptureThumbs {
  [MenuItem("Indie Founder 3D/Capture Furniture Thumbnails")]
  public static void Capture() {
   System.IO.Directory.CreateDirectory("Builds/thumbs");
   var camGo = new GameObject("ThumbCam"); var cam = camGo.AddComponent<Camera>(); cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(1, 0, 1, 1); cam.enabled = false;
   var lightGo = new GameObject("ThumbLight"); var l = lightGo.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.1f; l.shadows = LightShadows.Soft; lightGo.transform.rotation = Quaternion.Euler(45, -35, 0);
   var origin = new Vector3(500, 0, 500); int n = 0;
   try {
    foreach (var f in Furn3D.All) {
     var root = new GameObject("Thumb " + f.id); root.transform.position = origin; FurnitureVisual.Build(root.transform, f.id);
     var rs = root.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
     var dir = Quaternion.Euler(0, 45, 0) * new Vector3(0, 9, -11).normalized;
     cam.transform.position = b.center + dir * 20f; cam.transform.LookAt(b.center); cam.nearClipPlane = .1f; cam.farClipPlane = 60f;
     cam.orthographicSize = Mathf.Max(b.size.y * .62f, Mathf.Max(b.size.x, b.size.z) * .5f) + .12f;
     var rt = new RenderTexture(512, 512, 24) { antiAliasing = 8 }; cam.targetTexture = rt; cam.Render();
     RenderTexture.active = rt; var tex = new Texture2D(512, 512, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 512, 512), 0, 0); tex.Apply();
     System.IO.File.WriteAllBytes("Builds/thumbs/" + f.id + ".png", tex.EncodeToPNG());
     RenderTexture.active = null; cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(tex); Object.DestroyImmediate(root); n++;
    }
   } finally { Object.DestroyImmediate(camGo); Object.DestroyImmediate(lightGo); }
   Debug.Log("[Thumbs] saved " + n + " thumbnails to Builds/thumbs");
  }
 }
}
