using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
namespace IndieFounder.ThreeD {
 /// <summary>S20: the hand-made room had no left wall and looked half finished from the default camera. The wall, its baseboard and the three
 /// posters are real scene objects under "West wall" in S05 (made by the neighbourhood bake): move, recolour or swap the posters in the editor.
 /// At run time this stretches the wall when the room grows north and cuts it away (shadow only) when the camera moves behind it, like
 /// <see cref="WallCutaway"/>. A scene without it gets the same wall built in memory.</summary>
 public class WestWall : MonoBehaviour {
  public const string RootName = "West wall";
  public const float Height = 2.7f;
  class Part { public Transform t; public Vector3 pos, scale; public bool stretch; }
  Foundation host; readonly List<Part> parts = new List<Part>(); readonly List<Renderer> cutters = new List<Renderer>(); int ez = -1; bool cut, built;
  /// <summary>Poster colours of the default wall.</summary>
  public static readonly Color[] Art = { new Color(.78f, .33f, .24f), new Color(.95f, .70f, .24f), new Color(.18f, .61f, .55f) };

  /// <summary>Finds the scene's west wall or builds one in memory, then starts driving it.</summary>
  public static WestWall Attach(Foundation f, Transform office) {
   WestWall w = null; foreach (var go in f.gameObject.scene.GetRootGameObjects()) { w = go.GetComponent<WestWall>(); if (w != null) break; }
   bool fresh = w == null; if (fresh) w = Build(office, c => Flat(c)).AddComponent<WestWall>();
   w.built = fresh; w.Init(f); return w;
  }
  /// <summary>Makes the wall objects for the 6 × 6 room (west side, x = −3). Materials for the frames and art come from <paramref name="flat"/>.</summary>
  public static GameObject Build(Transform office, System.Func<Color, Material> flat) {
   var root = new GameObject(RootName).transform; Material wm = null, bm = null;
   if (office != null) foreach (Transform t in office) { var r = t.GetComponent<Renderer>(); if (r == null) continue; if (t.name == "North left") wm = r.sharedMaterial; else if (t.name == "Baseboard north") bm = r.sharedMaterial; }
   if (wm == null) wm = flat(new Color(.85f, .84f, .81f)); if (bm == null) bm = wm;
   var wall = Box("Wall", wm, root); wall.position = new Vector3(-3.07f, Height / 2, .035f); wall.localScale = new Vector3(.14f, Height, 6.07f);
   var board = Box("Baseboard", bm, root); board.position = new Vector3(-2.98f, .07f, 0); board.localScale = new Vector3(.04f, .14f, 6);
   var frame = flat(new Color(.15f, .13f, .12f)); var label = flat(new Color(.98f, .95f, .89f));
   for (int i = 0; i < Art.Length; i++) {
    var p = new GameObject("Poster " + (i + 1)).transform; p.SetParent(root, false); p.position = new Vector3(-2.97f, 1.75f, -.55f + (i - 1) * 1.15f);
    var a = Box("Frame", frame, p); a.localScale = new Vector3(.05f, 1f, .8f); var b = Box("Art", flat(Art[i]), p); b.localPosition = new Vector3(.03f, 0, 0); b.localScale = new Vector3(.04f, .86f, .66f); var c = Box("Label", label, p); c.localPosition = new Vector3(.05f, -.2f, 0); c.localScale = new Vector3(.03f, .1f, .4f);
   }
   return root.gameObject;
  }
  static Material Flat(Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", .05f); return m; }
  static Transform Box(string n, Material m, Transform parent) {
   var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n; var col = g.GetComponent<Collider>(); if (Application.isPlaying) Destroy(col); else DestroyImmediate(col);
   g.transform.SetParent(parent, false); g.GetComponent<Renderer>().sharedMaterial = m; return g.transform;
  }

  void Init(Foundation f) {
   host = f; parts.Clear(); cutters.Clear();
   foreach (Transform t in transform) parts.Add(new Part { t = t, pos = t.localPosition, scale = t.localScale, stretch = t.name == "Wall" || t.name == "Baseboard" });
   foreach (var r in GetComponentsInChildren<Renderer>(true)) if (r.transform.name != "Baseboard") cutters.Add(r); // the baseboard stays as the outline
  }
  void OnDestroy() { if (built) foreach (var r in GetComponentsInChildren<Renderer>(true)) if (r.sharedMaterial != null && r.transform.name != "Wall" && r.transform.name != "Baseboard") Destroy(r.sharedMaterial); }

  void LateUpdate() {
   if (host == null || host.Cam == null || host.Expander == null) return; int z = host.Expander.Ez;
   if (z != ez) { ez = z; foreach (var p in parts) { if (p.t == null) continue; p.t.localPosition = p.pos + new Vector3(0, 0, z * .5f); if (p.stretch) p.t.localScale = new Vector3(p.scale.x, p.scale.y, p.scale.z + z); } }
   var o = host.Cam.transform.position - host.Expander.Center; o.y = 0; float sx = o.x / Mathf.Max(.001f, o.magnitude); bool c = !host.InTitle && (cut ? sx < -.12f : sx < -.25f);
   if (c == cut) return; cut = c;
   foreach (var r in cutters) if (r != null) r.shadowCastingMode = c ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
  }
 }
}
