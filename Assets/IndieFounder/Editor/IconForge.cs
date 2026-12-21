using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
namespace IndieFounder.EditorTools {
 /// <summary>S19: draws the few extra line icons the Room Builder / HUD need, in the same style as the set in
 /// Resources/FounderOS/Icons (white 2px strokes on a 24-unit grid, 128 px, round caps). Menu: Indie Founder 3D/Forge S19 icons.</summary>
 public static class IconForge {
  const int Px = 128; const float K = Px / 24f, W = 1f; // stroke half-width in grid units
  abstract class Shape { public abstract float D(Vector2 p); }
  class Seg : Shape { Vector2 a, b; public Seg(float x0, float y0, float x1, float y1) { a = new Vector2(x0, y0); b = new Vector2(x1, y1); }
   public override float D(Vector2 p) { var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude); return (p - (a + ab * t)).magnitude; } }
  class Arc : Shape { Vector2 c; float r, a0, a1; public Arc(float x, float y, float r, float deg0, float deg1) { c = new Vector2(x, y); this.r = r; a0 = deg0; a1 = deg1; }
   public override float D(Vector2 p) { var v = p - c; float a = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg; if (a < a0) a += 360; if (a <= a1) return Mathf.Abs(v.magnitude - r);
    var e0 = c + new Vector2(Mathf.Cos(a0 * Mathf.Deg2Rad), Mathf.Sin(a0 * Mathf.Deg2Rad)) * r; var e1 = c + new Vector2(Mathf.Cos(a1 * Mathf.Deg2Rad), Mathf.Sin(a1 * Mathf.Deg2Rad)) * r; return Mathf.Min((p - e0).magnitude, (p - e1).magnitude); } }
  class Dot : Shape { Vector2 c; float r; public Dot(float x, float y, float r) { c = new Vector2(x, y); this.r = r; } public override float D(Vector2 p) => Mathf.Max(0, (p - c).magnitude - r + W) ; }
  static Shape L(float a, float b, float c, float d) => new Seg(a, b, c, d);
  static Shape C(float x, float y, float r) => new Arc(x, y, r, 0, 360);
  // y grows downwards in Lucide; arcs use screen angles (0 = right, 90 = down)
  static readonly Dictionary<string, Shape[]> Icons = new Dictionary<string, Shape[]> {
   { "ic_move", new[] { L(12,2,12,22), L(2,12,22,12), L(9,5,12,2), L(15,5,12,2), L(9,19,12,22), L(15,19,12,22), L(5,9,2,12), L(5,15,2,12), L(19,9,22,12), L(19,15,22,12) } },
   { "ic_rotate-cw", new Shape[] { new Arc(12,12,9,0,325), L(21,3,21,8), L(21,8,16,8) } },
   { "ic_rotate-ccw", new Shape[] { new Arc(12,12,9,-145,180), L(3,3,3,8), L(3,8,8,8) } },
   { "ic_undo-2", new Shape[] { L(9,14,4,9), L(4,9,9,4), L(4,9,14.5f,9), new Arc(14.5f,14.5f,5.5f,-90,90), L(14.5f,20,11,20) } },
   { "ic_redo-2", new Shape[] { L(15,14,20,9), L(20,9,15,4), L(20,9,9.5f,9), new Arc(9.5f,14.5f,5.5f,90,270), L(9.5f,20,13,20) } },
   { "ic_palette", new Shape[] { new Arc(12,12,10,-30,300), L(20.66f,7,16,12), new Arc(17.5f,16.5f,2.2f,0,360), new Dot(8,8,1.6f), new Dot(12,6.5f,1.6f), new Dot(16.5f,8.5f,1.6f), new Dot(7,13,1.6f) } },
   { "ic_search", new[] { C(11,11,7), L(21,21,16.2f,16.2f) } },
   { "ic_eye", new Shape[] { new Arc(12,22,13.5f,-132,-48), new Arc(12,2,13.5f,48,132), C(12,12,3) } },
   { "ic_ellipsis", new Shape[] { new Dot(5,12,1.8f), new Dot(12,12,1.8f), new Dot(19,12,1.8f) } },
   { "ic_locate", new[] { C(12,12,7), L(12,2,12,5), L(12,19,12,22), L(2,12,5,12), L(19,12,22,12) } },
   { "ic_pencil", new[] { L(4,20,5,15), L(5,15,16,4), L(16,4,20,8), L(20,8,9,19), L(9,19,4,20), L(13.5f,6.5f,17.5f,10.5f) } },
   { "ic_volume-2", new[] { L(3,9,3,15), L(3,15,7,15), L(7,15,12,19), L(12,19,12,5), L(12,5,7,9), L(7,9,3,9), new Arc(12,12,4.5f,-50,50), new Arc(12,12,8,-50,50) } },
   { "ic_volume-x", new[] { L(3,9,3,15), L(3,15,7,15), L(7,15,12,19), L(12,19,12,5), L(12,5,7,9), L(7,9,3,9), L(16,9,22,15), L(22,9,16,15) } },
   { "ic_award", new Shape[] { C(12,8,6), L(8.5f,13,7,22), L(7,22,12,19), L(12,19,17,22), L(17,22,15.5f,13) } },
   { "ic_globe", new Shape[] { C(12,12,10), L(2,12,22,12), new Arc(12,12,10,-90,90), new Arc(22,12,14.1f,135,225), new Arc(2,12,14.1f,-45,45) } },
  };
  [MenuItem("Indie Founder 3D/Forge S19 icons")]
  public static void Forge() {
   foreach (var kv in Icons) {
    var path = "Assets/IndieFounder/Resources/FounderOS/Icons/" + kv.Key + ".png";
    var tex = new Texture2D(Px, Px, TextureFormat.RGBA32, false); var px = new Color[Px * Px];
    for (int y = 0; y < Px; y++) for (int x = 0; x < Px; x++) {
     var p = new Vector2((x + .5f) / K, (Px - 1 - y + .5f) / K); float d = float.MaxValue; foreach (var s in kv.Value) d = Mathf.Min(d, s.D(p));
     float a = Mathf.Clamp01((W - d) * K + .5f); px[y * Px + x] = new Color(1, 1, 1, a);
    }
    tex.SetPixels(px); tex.Apply(); System.IO.File.WriteAllBytes(path, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
    AssetDatabase.ImportAsset(path);
    var src = (TextureImporter)AssetImporter.GetAtPath("Assets/IndieFounder/Resources/FounderOS/Icons/ic_x.png"); var imp = (TextureImporter)AssetImporter.GetAtPath(path);
    if (src != null && imp != null) { EditorUtility.CopySerialized(src, imp); imp.SaveAndReimport(); }
   }
   Debug.Log("[IconForge] " + Icons.Count + " icons written");
  }
 }
}
