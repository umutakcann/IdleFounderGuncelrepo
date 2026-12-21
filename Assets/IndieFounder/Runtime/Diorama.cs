using System.Collections.Generic;
using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S16 outdoor look: the office stands on one tidy diorama island (grass top, soil and stone layers) instead of loose grass
 /// clumps floating in the air. A few trees and bushes sit on the island's back corners, cloned from the scene's tree prefabs, and the island
 /// grows with the room (room expansion). Rebuilt only when the room size changes.</summary>
 public class Diorama : MonoBehaviour {
  const float Margin = 1.9f;
  Foundation host; Transform root, grass, soil, stone, rim; readonly List<GameObject> props = new List<GameObject>();
  GameObject treeA, treeB, bush; Vector2 size = -Vector2.one;
  static Material Mat(string name, Color c) {
   var sh = Shader.Find("Universal Render Pipeline/Lit"); var m = new Material(sh) { name = name };
   m.SetColor("_BaseColor", c); if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", .05f); return m;
  }
  public void Init(Foundation f) {
   host = f; root = new GameObject("Diorama (runtime)").transform;
   var gm = Mat("Diorama grass", new Color(.40f, .62f, .30f)); var sm = Mat("Diorama soil", new Color(.42f, .29f, .20f)); var km = Mat("Diorama stone", new Color(.30f, .27f, .30f)); var rm = Mat("Diorama rim", new Color(.33f, .52f, .25f));
   grass = Slab("Grass", gm, true); rim = Slab("Grass rim", rm, false); soil = Slab("Soil", sm, false); stone = Slab("Stone", km, false);
   // tree prefabs: the scene keeps them (hidden) under "Outdoor (old, hidden)"; any root or child with these names works
   foreach (var go in gameObject.scene.GetRootGameObjects()) foreach (var t in go.GetComponentsInChildren<Transform>(true)) {
    if (treeA == null && t.name.StartsWith("AnimeTree_01")) treeA = t.gameObject;
    if (treeB == null && t.name.StartsWith("AnimeTree_08")) treeB = t.gameObject;
    if (bush == null && t.name.StartsWith("AnimeBush_01")) bush = t.gameObject;
   }
  }
  Transform Slab(string n, Material m, bool shadows) {
   var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n; Destroy(g.GetComponent<Collider>()); g.transform.SetParent(root, false);
   var r = g.GetComponent<Renderer>(); r.sharedMaterial = m; r.receiveShadows = true; r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.Off; return g.transform;
  }
  void Update() {
   if (host == null || host.Expander == null) return; var s = host.Expander.Size; if (s != size) { size = s; Layout(); }
   // like the wall cutaway: a tree between the camera and the office keeps only its shadow, so the room is never hidden (360° camera)
   var cam = Camera.main; if (cam == null) return; var f = cam.transform.forward; f.y = 0; if (f.sqrMagnitude < 1e-4f) return; f.Normalize();
   var c = host.Expander.Center; float half = Mathf.Max(s.x, s.y) * .5f;
   foreach (var p in props) {
    if (p == null) continue; var d = p.transform.position - c; d.y = 0;
    bool near = Vector3.Dot(d, f) < -half * .35f; // on the camera's side of the room
    foreach (var r in p.GetComponentsInChildren<Renderer>()) { var m = near ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On; if (r.shadowCastingMode != m) r.shadowCastingMode = m; }
   }
  }
  void Layout() {
   float x0 = -3 - Margin, x1 = 3 + host.Expander.Ex + Margin, z0 = -3 - Margin, z1 = 3 + host.Expander.Ez + Margin;
   float cx = (x0 + x1) * .5f, cz = (z0 + z1) * .5f, w = x1 - x0, d = z1 - z0;
   Place(grass, cx, -.16f, cz, w, .22f, d);           // top just under the office floor
   Place(rim, cx, -.33f, cz, w + .06f, .14f, d + .06f); // a darker lip, like turf hanging over the edge
   Place(soil, cx, -.85f, cz, w - .1f, .92f, d - .1f);
   Place(stone, cx, -1.55f, cz, w - .5f, .5f, d - .5f);
   foreach (var p in props) if (p != null) Destroy(p); props.Clear();
   // trees and bushes only along the two back edges (x = x1 and z = z1); the camera side stays open so nothing hides the office
   Prop(treeA, x1 - 1.0f, z1 - 1.0f, .85f, 20); Prop(treeB, x1 - .9f, cz - .6f, .7f, 140); Prop(treeB, cx - .4f, z1 - .9f, .75f, 75);
   Prop(treeA, x0 + 1.1f, z1 - 1.0f, .62f, 250); Prop(treeA, x1 - 1.0f, z0 + 1.0f, .58f, 300);
   Prop(bush, x1 - .7f, z1 - 2.5f, .65f, 10); Prop(bush, x1 - 2.5f, z1 - .7f, .6f, 200); Prop(bush, x1 - .7f, cz + 1.5f, .55f, 95); Prop(bush, x0 + 2.5f, z1 - .7f, .55f, 310); Prop(bush, cx + 1.6f, z1 - .7f, .5f, 45);
  }
  static void Place(Transform t, float x, float y, float z, float sx, float sy, float sz) { t.position = new Vector3(x, y, z); t.localScale = new Vector3(sx, sy, sz); }
  void Prop(GameObject src, float x, float z, float scale, float yaw) {
   if (src == null) return; var c = Instantiate(src, root); c.SetActive(true); c.name = src.name + " (diorama)";
   c.transform.position = new Vector3(x, -.05f, z); c.transform.rotation = Quaternion.Euler(0, yaw, 0); c.transform.localScale = src.transform.lossyScale * scale;
   // trees keep their own pivot at the trunk base; drop them so the lowest point meets the grass
   var rs = c.GetComponentsInChildren<Renderer>(); if (rs.Length > 0) { var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); c.transform.position += Vector3.up * (-.05f - b.min.y); }
   props.Add(c);
  }
 }
}
