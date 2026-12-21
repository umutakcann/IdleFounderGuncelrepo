using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
namespace IndieFounder.ThreeD {
 public enum NeighborhoodStyle { Day, Sunset, Evening }
 /// <summary>S20 neighbourhood: the studio is a house on a street, the road runs right behind the window with cars passing, trees, houses and
 /// street lamps around it. The street is made of real scene objects under "Neighbourhood" in S05 (menu Indie Founder 3D ▸ Bake Neighbourhood),
 /// each with a <see cref="NeighborhoodPiece"/>: they can be moved, copied or deleted in the editor. This component only drives them: it
 /// follows room growth, moves the cars and keeps tall things between the camera and the room as shadow only. A scene without the baked
 /// street (tests, old saves of the scene) gets the same street built in memory.</summary>
 public class Neighborhood : MonoBehaviour {
  public const string RootName = "Neighbourhood";
  public static NeighborhoodStyle Style = NeighborhoodStyle.Day;
  class Tall { public Renderer[] r; public Bounds b; public bool cut; }
  Foundation host; Vector2 size = -Vector2.one; readonly List<NeighborhoodPiece> pieces = new List<NeighborhoodPiece>(), drivers = new List<NeighborhoodPiece>(); readonly List<Tall> talls = new List<Tall>(); readonly List<Object> owned = new List<Object>();
  public Transform Root { get; private set; }
  /// <summary>True when the street came from the scene (baked objects), false when it was built in memory.</summary>
  public bool FromScene { get; private set; }

  public void Init(Foundation f) {
   host = f; Root = Find(gameObject.scene); FromScene = Root != null;
   if (Root == null) { var kit = new NeighborhoodKit(Style); Root = kit.Build(gameObject.scene).transform; owned.AddRange(kit.Meshes); owned.Add(kit.Lit); owned.Add(kit.Glow); owned.Add(kit.Palette); ApplyLighting(Style); HideCeilingLights(gameObject.scene); }
   foreach (var p in Root.GetComponentsInChildren<NeighborhoodPiece>(true)) { p.Capture(); pieces.Add(p); if (p.drive != 0) drivers.Add(p); }
  }
  /// <summary>The baked street root of the scene, or null.</summary>
  public static Transform Find(Scene s) { if (!s.IsValid()) return null; foreach (var go in s.GetRootGameObjects()) if (go.name == RootName && go.GetComponentInChildren<NeighborhoodPiece>(true) != null) return go.transform; return null; }
  void OnDestroy() { if (!FromScene && Root != null) Destroy(Root.gameObject); foreach (var o in owned) if (o != null) Destroy(o); }

  /// <summary>Sun and sky colour of the style. The bake writes them into the scene (edit them there); the in-memory street sets them at start.</summary>
  public static void ApplyLighting(NeighborhoodStyle style) {
   Light sun = RenderSettings.sun; if (sun == null) foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional && (sun == null || l.intensity > sun.intensity)) sun = l;
   RenderSettings.ambientMode = AmbientMode.Flat;
   if (style == NeighborhoodStyle.Day) { if (sun != null) { sun.color = C("#FFF4E0"); sun.intensity = 1.2f; } RenderSettings.ambientLight = C("#8E9BB5"); }
   else if (style == NeighborhoodStyle.Sunset) { if (sun != null) { sun.color = C("#FFB978"); sun.intensity = 1.25f; } RenderSettings.ambientLight = C("#8A7596"); }
   else { if (sun != null) { sun.color = C("#8FA6FF"); sun.intensity = .55f; } RenderSettings.ambientLight = C("#565C8E"); }
  }
  /// <summary>The ceiling lamps hang from a ceiling that is never drawn.</summary>
  public static void HideCeilingLights(Scene s) { foreach (var go in s.GetRootGameObjects()) if (go.name.Contains("CeilingLight")) foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.enabled = false; }
  static Color C(string s) { ColorUtility.TryParseHtmlString(s, out var c); return c; }

  void Update() {
   if (host == null || host.Expander == null || Root == null) return; var s = host.Expander.Size;
   if (s != size) { size = s; foreach (var p in pieces) if (p != null) p.Apply(host.Expander.Ex, host.Expander.Ez); CollectTalls(); }
   float dt = Mathf.Min(Time.deltaTime, .1f);
   foreach (var c in drivers) { if (c == null) continue; var p = c.transform.position; p.x += c.drive * dt; if (p.x > 36) p.x = -36; if (p.x < -36) p.x = 36; c.transform.position = p; }
   var cam = Camera.main; if (cam == null) return; var f = cam.transform.forward; f.y = 0; if (f.sqrMagnitude < 1e-4f) return; f.Normalize(); var ctr = host.Expander.Center;
   float hx = size.x / 2, hz = size.y / 2;
   foreach (var t in talls) {
    bool hit = Covers(t.b, f, ctr, hx, hz); if (hit == t.cut) continue; t.cut = hit; foreach (var r in t.r) if (r != null) r.shadowCastingMode = hit ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
   }
  }
  void CollectTalls() {
   foreach (var t in talls) if (t.cut) foreach (var r in t.r) if (r != null) r.shadowCastingMode = ShadowCastingMode.On;
   talls.Clear();
   foreach (var p in pieces) { if (p == null || !p.hideInFront || !p.gameObject.activeInHierarchy) continue; var rs = p.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); talls.Add(new Tall { r = rs, b = b }); }
  }

  /// <summary>True when the object's silhouette, projected along the flat view direction, would reach the room (camera looks down at about 39°).</summary>
  public static bool Covers(Bounds b, Vector3 view, Vector3 room, float hx, float hz) {
   float reach = b.max.y / .8f; for (float k = 0; k <= 1; k += .25f) { var w = b.center + view * (reach * k); if (Mathf.Abs(w.x - room.x) < hx + b.extents.x * .8f && Mathf.Abs(w.z - room.z) < hz + b.extents.z * .8f) return true; }
   return false;
  }
 }

 /// <summary>Builds the street as plain scene objects for the 6 × 6 room. Low-poly meshes share one palette material; glowing faces use a second,
 /// unlit one. Used by the editor bake (which saves meshes and materials as assets) and, as a fallback, at run time.</summary>
 public class NeighborhoodKit {
  public readonly List<Mesh> Meshes = new List<Mesh>(); public readonly Material Lit, Glow; public readonly Texture2D Palette;
  /// <summary>How a tree source is copied into the street. The editor bake links the copy to its prefab.</summary>
  public Func<GameObject, Transform, (GameObject go, float scale)> Spawn = (src, parent) => (Object.Instantiate(src, parent), 1f);
  readonly NeighborhoodStyle style; readonly Dictionary<Color32, int> index = new Dictionary<Color32, int>(); readonly Dictionary<string, Transform> groups = new Dictionary<string, Transform>();
  const int P = 16; readonly System.Random rnd = new System.Random(12); Transform root; GameObject treeA, treeB, bush;
  bool Night => style == NeighborhoodStyle.Evening;
  float R(float a = 0, float b = 1) => a + (float)rnd.NextDouble() * (b - a);
  static Color C(string s) { ColorUtility.TryParseHtmlString(s, out var c); return c; }
  // how a piece follows room growth: (west, east, south, north) edge weights
  static readonly Vector4 Fix = Vector4.zero, N = new Vector4(0, 0, 1, 1), E = new Vector4(1, 1, 0, 0), NE = new Vector4(1, 1, 1, 1), Mid = new Vector4(.5f, .5f, 1, 1), Half = new Vector4(.5f, .5f, .5f, .5f);

  public NeighborhoodKit(NeighborhoodStyle style) {
   this.style = style; Palette = new Texture2D(P, P, TextureFormat.RGB24, false) { name = "Neighbourhood palette", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
   Lit = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Neighbourhood" }; Lit.SetTexture("_BaseMap", Palette); Lit.SetFloat("_Smoothness", .08f);
   var sh = Shader.Find("Universal Render Pipeline/Unlit"); if (sh == null) sh = Shader.Find("Sprites/Default"); Glow = new Material(sh) { name = "Neighbourhood glow", mainTexture = Palette }; if (Glow.HasProperty("_BaseMap")) Glow.SetTexture("_BaseMap", Palette);
  }
  Transform Group(string n) { if (!groups.TryGetValue(n, out var t)) { t = new GameObject(n).transform; t.SetParent(root, false); groups[n] = t; } return t; }

  /// <summary>Builds the whole street under a new "Neighbourhood" root in <paramref name="scene"/>.</summary>
  public GameObject Build(Scene scene) {
   foreach (var go in scene.GetRootGameObjects()) foreach (var t in go.GetComponentsInChildren<Transform>(true)) { if (treeA == null && t.name.StartsWith("AnimeTree_01")) treeA = t.gameObject; if (treeB == null && t.name.StartsWith("AnimeTree_08")) treeB = t.gameObject; if (bush == null && t.name.StartsWith("AnimeBush_01")) bush = t.gameObject; }
   root = new GameObject(Neighborhood.RootName).transform;
   if (SceneManager.GetActiveScene() != scene && scene.IsValid()) SceneManager.MoveGameObjectToScene(root.gameObject, scene);
   Layout(); Palette.Apply(false); return root.gameObject;
  }

  void Layout() {
   const float e = 3, n = 3; bool shops = style == NeighborhoodStyle.Sunset, side = style == NeighborhoodStyle.Day;
   Color grass = C(Night ? "#4C7A5A" : shops ? "#7FA856" : "#7DB85C"), grass2 = C(Night ? "#446F54" : shops ? "#769D50" : "#72AC54"), road = C("#4A4C5E"), line = C("#F1EAD2"), walk = C("#CFC8BE"), curb = C("#B3ACA4"), path = C("#D9C7A6");
   var g = new Builder(this); for (int i = -9; i < 9; i++) g.Box(i * 5 + 2.5f, -.2f, 0, 5, .16f, 90, i % 2 == 0 ? grass : grass2); Ground("Lawn", g, Half); // mown stripes
   g = new Builder(this); g.Box(0, -.12f, 0, e + 3 + 1.1f, .1f, n + 3 + 1.1f, walk); Ground("Foundation strip", g, new Vector4(0, 1, 0, 1));
   // main street, right behind the window
   g = new Builder(this); g.Box(0, -.115f, n + 1.0f, 90, .14f, .8f, walk); g.Box(0, -.11f, n + 1.45f, 90, .1f, .1f, curb); g.Box(0, -.14f, n + 3.1f, 90, .1f, 3.2f, road); g.Box(0, -.11f, n + 4.75f, 90, .1f, .1f, curb); g.Box(0, -.115f, n + 5.25f, 90, .14f, .9f, walk);
   for (int i = -22; i < 22; i++) if (Mathf.Abs(i * 2 + 4.6f) > 1.1f) g.Box(i * 2, -.085f, n + 3.1f, .95f, .01f, .1f, line); Ground("Main street", g, Mid); // no lane dash under the crossing
   g = new Builder(this); for (int i = 0; i < 6; i++) g.Box(-4.6f, -.083f, n + 1.8f + i * .52f, 1.1f, .012f, .27f, line); Ground("Crossing", g, N);
   g = new Builder(this); g.Box(0, -.14f, n + 18.2f, 90, .1f, 3, road); for (int i = -22; i < 22; i++) g.Box(i * 2, -.085f, n + 18.2f, .95f, .01f, .1f, line); Ground("Back street", g, Mid);
   float sx = e + 5.4f;
   if (side) { // side street: the studio stands on a corner
    float z0 = -45, z1 = n + 1.5f; g = new Builder(this); g.Box(sx, -.139f, (z0 + z1) / 2, 2.9f, .1f, z1 - z0, road); g.Box(sx - 1.85f, -.115f, (z0 + n + .6f) / 2, .7f, .14f, n + .6f - z0, walk); g.Box(sx + 1.85f, -.115f, (z0 + n + .6f) / 2, .7f, .14f, n + .6f - z0, walk);
    for (int i = -20; i < 1; i++) g.Box(sx, -.085f, i * 2, .1f, .01f, .95f, line); Ground("Side street", g, new Vector4(1, 1, 0, 1));
    g = new Builder(this); for (int i = 0; i < 6; i++) g.Box(sx - 1.15f + i * .46f, -.083f, n - .1f, .24f, .012f, 1.0f, line); Ground("Side crossing", g, NE);
   }
   // the studio's own garden: path, fence, mailbox, flowers
   g = new Builder(this); g.Box(-1.2f, -.1f, -5.2f, 1f, .06f, 3.3f, path); g.Box(-1.2f, -.1f, -7.2f, 14, .06f, .8f, path); Ground("Garden path", g, Fix);
   var fence = C(Night ? "#C9CCE0" : "#FBF6EC"); float fz = -6.4f, xl = -6.2f, xr = e + 2.6f;
   g = new Builder(this); for (float x = xl; x < -1.9f; x += .42f) g.Box(x, .16f, fz, .13f, .5f, .05f, fence); g.Box((xl - 1.95f) / 2, .2f, fz, -1.95f - xl, .06f, .04f, fence); Ground("Fence (front, left)", g, Fix);
   g = new Builder(this); for (float x = xl + Mathf.Ceil((-.45f - xl) / .42f) * .42f; x <= xr; x += .42f) g.Box(x, .16f, fz, .13f, .5f, .05f, fence); g.Box((xr - .45f) / 2, .2f, fz, xr + .45f, .06f, .04f, fence); Ground("Fence (front, right)", g, new Vector4(0, 1, 0, 0));
   g = new Builder(this); for (float z = fz + .42f; z <= n; z += .42f) g.Box(xl, .16f, z, .05f, .5f, .13f, fence); g.Box(xl, .2f, (fz + n) / 2, .04f, .06f, n - fz, fence); Ground("Fence (side)", g, new Vector4(0, 0, 0, 1));
   g = new Builder(this); g.Box(0, .15f, 0, .07f, .5f, .07f, C("#6B4A3A")); g.Box(0, .46f, 0, .22f, .2f, .36f, C("#E4572E")); Place(g, "Mailbox", -.35f, -6.75f, 0, "Garden", Fix, false);
   string[] fl = { "#FF7A8A", "#FFD25E", "#C79BFF", "#FFFFFF" }; var front = new Builder(this); var east = new Builder(this);
   for (int i = 0; i < 46; i++) { bool a = i % 2 == 0; float x = a ? R(-2.9f, e) : R(e + .75f, e + 1.3f), z = a ? R(-4.2f, -3.75f) : R(-2.9f, n - .4f); if (Mathf.Abs(x + 1.2f) < .6f && a) continue; var b = a ? front : east; b.Box(x, -.02f, z, .05f, .2f, .05f, C("#4E8A45")); b.Box(x, .1f, z, .13f, .1f, .13f, C(fl[rnd.Next(4)])); }
   Ground("Flowers (front)", front, new Vector4(0, 1, 0, 0), "Garden"); Ground("Flowers (side)", east, new Vector4(1, 1, 0, 1), "Garden");
   if (Night) Park(e); else if (shops) Terrace(e);

   // opposite side of the street
   if (shops) { float x = -27; int k = 0; while (x < 30) { float w = R(3f, 3.7f); Townhouse(x + w / 2, n + 7.5f, w, R(3.0f, 3.9f), k++); x += w; if (k % 4 == 0) { Tree(treeB, x + .8f, n + 7.2f, .8f, Mid); x += 1.7f; } } }
   else for (int i = -6; i <= 6; i++) { House(i * 5.1f + 1.2f, n + 8f, 180, Mid); Tree(i % 2 == 0 ? treeA : treeB, i * 5.1f + 3.75f, n + 7.3f, R(.7f, .9f), Mid); }
   for (int i = -6; i <= 6; i++) { House(i * 5.1f - .6f, n + 13.2f, 0, Mid); Tree(treeB, i * 5.1f + 1.95f, n + 11.4f + R(0, 1.5f), R(.75f, 1f), Mid); House(i * 5.1f + .8f, n + 22.4f, 180, Mid); }
   // left neighbours, and the blocks on the camera side
   for (int j = -4; j <= 0; j++) { float z = n - 2.6f + j * 5.3f; House(-10.6f, z, 90, N); House(-16f, z, -90, N); Tree(j % 2 == 0 ? treeA : treeB, -7.4f, z + 2.6f, R(.75f, .95f), N); }
   if (side) for (int j = -5; j <= 0; j++) { House(sx + 4.7f, n - 3.2f + j * 5.2f, -90, NE); House(sx + 10.4f, n - 3.2f + j * 5.2f, 90, NE); Tree(treeB, sx + 2.9f, n - .6f + j * 5.2f, .7f, NE); }
   else for (int j = -5; j <= 0; j++) { float z = n - 3.2f + j * 5.2f; House(e + 13.5f, z, -90, NE); House(e + 19f, z, 90, NE); Tree(j % 2 == 0 ? treeB : treeA, e + 10.4f, z + 2.4f, R(.75f, .95f), NE); }
   for (int i = -1; i <= 2; i++) if (!side || Mathf.Abs(i * 5.2f - 1 - sx) > 4.2f) { House(i * 5.2f - 1, -12.6f, 0, Fix); Tree(treeA, i * 5.2f + 1.6f, -11.2f, .8f, Fix); }
   // trees along the street and in the garden
   Tree(treeA, -5.2f, n - .9f, .8f, N); Tree(treeB, -5.1f, -1.6f, .72f, Fix); Tree(treeB, e + 1.9f, n - .5f, .72f, NE); Tree(treeA, xl + .9f, fz + .9f, .55f, Fix);
   for (int i = 0; i < 9; i++) Tree(bush, -5.6f + i * .02f, -4.6f + i * .85f, .42f, Fix); for (int i = 0; i < 5; i++) Tree(bush, e + 1.9f, -4.8f + i * 1.05f, .4f, E);
   Tree(bush, 1.6f, n + .42f, .32f, N); Tree(bush, -.6f, n + .42f, .3f, N);
   for (int i = -5; i <= 5; i++) Lamp(i * 6.2f - 2.6f, n + 5.05f, -1, Mid);
   Lamp(e + 1.1f, n + .85f, 1, NE); Lamp(-6.7f, n + .85f, 1, N); Lamp(xl + 2.6f, -6.8f, -1, Fix);
   string[] cc = { "#E4572E", "#FFC145", "#4D9DE0", "#F4F1EA", "#6A4C93" }; for (int i = 0; i < 5; i++) { bool ea = i % 2 == 0; MakeCar(-28 + i * 13.5f + (ea ? 9 : 0), n + (ea ? 2.58f : 3.95f), ea ? 1 : -1, C(cc[i]), ea ? 1.7f : -1.5f, N, 0, i % 3); }
   MakeCar(-9.5f, n + 1.68f, 1, C("#7FB7A8"), 0, N, 0, 1); // parked at the kerb, clear of the passing lane if (side) MakeCar(sx + .8f, -4.5f, 1, C("#F28F3B"), 0, E, 90);
  }

  void Terrace(float e) { // café terrace on the right side
   var g = new Builder(this); g.Box(e + 5.6f, -.1f, -.4f, 5.4f, .06f, 6.6f, C("#D8B894")); string[] um = { "#E4572E", "#F6E3C5", "#3FA796", "#FFC145" };
   for (int i = 0; i < 4; i++) { float x = e + 4.4f + (i % 2) * 2.5f, z = -2.2f + (i / 2) * 3.2f; g.Cyl(x, .28f, z, .42f, .05f, C("#FFFFFF"), 10); g.Cyl(x, .1f, z, .05f, .4f, C("#55506A"), 6); g.Cyl(x, .75f, z, .035f, 1.4f, C("#7A5A45"), 6); g.Cone(x, 1.3f, z, 1.0f, .42f, C(um[i]), 8); for (int k = 0; k < 4; k++) { float a = k * 1.571f + .78f; g.Cyl(x + Mathf.Cos(a) * .8f, .06f, z + Mathf.Sin(a) * .8f, .17f, .26f, C("#8C5B43"), 8); } }
   Ground("Café terrace", g, E);
  }
  void Park(float e) { // small park with a pond and benches on the right side
   var g = new Builder(this); var p = C("#B9A98C"); g.Box(e + 5.6f, -.1f, -.5f, .9f, .06f, 11, p); g.Box(e + 5.2f, -.099f, -4.2f, 7.4f, .06f, .9f, p); g.Cyl(e + 7.9f, -.09f, -.6f, 1.75f, .07f, C("#C8C2B8"), 18); g.Cyl(e + 7.9f, -.05f, -.6f, 1.5f, .04f, C("#3E7FA8"), 18);
   for (int i = 0; i < 3; i++) { float z = -2.4f + i * 2.1f; g.Box(e + 4.7f, .14f, z, .4f, .06f, 1.1f, C("#9A6A47")); g.Box(e + 4.5f, .36f, z, .06f, .34f, 1.1f, C("#9A6A47")); g.Box(e + 4.7f, .02f, z - .4f, .34f, .2f, .06f, C("#3A3850")); g.Box(e + 4.7f, .02f, z + .4f, .34f, .2f, .06f, C("#3A3850")); }
   Ground("Park", g, E);
  }

  static readonly string[] Wall = { "#F3D9B8", "#F7ECD2", "#B9D8DA", "#E9B4A6", "#CFC1E6", "#C9DDB4", "#F5C98B" }, Roof = { "#B5533C", "#5C5488", "#40688A", "#8E4252", "#6B5344" };
  void Window(Builder b, float x, float y, float z, float w, float h, bool front, int dir, bool on) {
   var fr = C("#FFFDF6"); var gl = on ? C(Night ? "#FFD98A" : "#FFE3A3") : C(Night ? "#38406B" : "#86B6CF"); float o = .03f * dir;
   if (front) { b.Box(x, y, z, w + .14f, h + .14f, .06f, fr); b.Box(x, y, z + o, w, h, .05f, gl, on); b.Box(x, y, z + o * 1.6f, .04f, h, .05f, fr); b.Box(x, y - h / 2 - .1f, z + o * 2, w + .24f, .06f, .16f, fr); }
   else { b.Box(x, y, z, .06f, h + .14f, w + .14f, fr); b.Box(x + o, y, z, .05f, h, w, gl, on); b.Box(x + o * 1.6f, y, z, .05f, h, .04f, fr); }
  }
  bool On() => R() < (Night ? .72f : style == NeighborhoodStyle.Sunset ? .45f : 0f);
  int houses;
  void House(float x, float z, float yaw, Vector4 follow) {
   var b = new Builder(this); var w = C(Wall[rnd.Next(Wall.Length)]); var rf = C(Roof[rnd.Next(Roof.Length)]); float W = R(3.1f, 3.7f), D = R(2.7f, 3.1f), H = R(1.75f, 2.35f);
   b.Box(0, H / 2 - .1f, 0, W, H + .2f, D, w); b.Box(0, .02f, 0, W + .1f, .3f, D + .1f, C("#A79C94")); b.Gable(0, H, 0, W + .5f, R(1.05f, 1.35f), D + .5f, rf, w, W, D); b.Box(W * .28f, H + .85f, -D * .12f, .36f, 1.0f, .36f, C("#A4604C"));
   float f = D / 2; b.Box(0, .55f, f, .72f, 1.3f, .06f, C("#FFFDF6")); b.Box(0, .52f, f + .03f, .56f, 1.16f, .06f, C(new[] { "#7A3E3A", "#35618A", "#3E7A5B" }[rnd.Next(3)])); b.Box(0, -.02f, f + .32f, 1.1f, .14f, .6f, C("#BDB3A8")); b.Box(0, 1.4f, f + .3f, 1.15f, .08f, .65f, rf); b.Box(-.5f, .68f, f + .55f, .07f, 1.4f, .07f, C("#FFFDF6")); b.Box(.5f, .68f, f + .55f, .07f, 1.4f, .07f, C("#FFFDF6"));
   Window(b, -W * .32f, .95f, f, .6f, .72f, true, 1, On()); Window(b, W * .32f, .95f, f, .6f, .72f, true, 1, On()); for (int s = -1; s <= 1; s += 2) { Window(b, s * W / 2, .95f, -D * .2f, .6f, .72f, false, s, On()); Window(b, s * W / 2, .95f, D * .24f, .5f, .72f, false, s, On()); Window(b, s * W * .25f, .95f, -f, .6f, .72f, true, -1, On()); }
   Place(b, "House " + (++houses).ToString("00"), x, z, yaw, "Houses", follow, true);
  }
  void Townhouse(float x, float z, float W, float H, int k) {
   var b = new Builder(this); var w = C(Wall[k % Wall.Length]); var rf = C(Roof[k % Roof.Length]); const float D = 3.2f; float f = D / 2;
   b.Box(0, H / 2 - .1f, 0, W, H + .2f, D, w); if (k % 3 == 1) { b.Box(0, H + .08f, 0, W + .16f, .2f, D + .16f, C("#FFFDF6")); b.Box(W * .2f, H + .4f, -.5f, .7f, .5f, .7f, C("#8D8796")); } else b.Gable(0, H, 0, W + .2f, 1.15f, D + .4f, rf, w, W, D);
   b.Box(0, .7f, f, W - .3f, 1.4f, .07f, C("#4A3F55")); Window(b, -W * .16f, .72f, f + .04f, W * .46f, .95f, true, 1, true); b.Box(W * .3f, .6f, f + .06f, .56f, 1.2f, .06f, C(Roof[(k + 2) % Roof.Length]));
   int st = 8; for (int i = 0; i < st; i++) { float sw = (W - .3f) / st; b.Slope(-W / 2 + .15f + sw * (i + .5f), 1.72f, 1.42f, f, .8f, sw, i % 2 == 0 ? C("#FFF8EA") : C(new[] { "#E4572E", "#3FA796", "#4D7EC9", "#E7A13B" }[k % 4])); }
   for (int s = -1; s <= 1; s++) for (float y = 2.35f; y < H - .35f; y += 1.15f) Window(b, s * W * .3f, y, f, .5f, .66f, true, 1, On()); for (int s = -1; s <= 1; s += 2) Window(b, s * W * .25f, H * .62f, -f, .5f, .7f, true, -1, On());
   Place(b, "Shop " + (k + 1).ToString("00"), x, z, 180, "Houses", Mid, true);
  }
  void Lamp(float x, float z, int dir, Vector4 follow) {
   var b = new Builder(this); var m = C("#34324A"); b.Cyl(0, 1.05f, 0, .045f, 2.3f, m, 6); b.Cyl(0, .02f, 0, .1f, .2f, m, 8); b.Box(0, 2.18f, dir * .25f, .05f, .05f, .55f, m); b.Box(0, 2.1f, dir * .5f, .22f, .1f, .26f, m); b.Box(0, 2.03f, dir * .5f, .17f, .06f, .2f, C(style == NeighborhoodStyle.Day ? "#F4EBD0" : "#FFE6A0"), style != NeighborhoodStyle.Day);
   var t = Place(b, "Street lamp", x, z, 0, "Street lamps", follow, true); if (!Night || Mathf.Abs(x) > 9) return; var l = new GameObject("Light").AddComponent<Light>(); l.transform.SetParent(t, false); l.transform.localPosition = new Vector3(0, 1.9f, dir * .5f); l.type = LightType.Point; l.range = 5; l.intensity = 5; l.color = C("#FFCF86"); l.shadows = LightShadows.None;
  }
  /// <summary>Low-poly car: a bevelled body and a glass cabin (side profiles extruded across the width), roof, pillars, bumpers, mirrors,
  /// lights and four tyres with bevelled tread and a hubcap. <paramref name="kind"/> 0 = hatchback, 1 = sedan (separate boot), 2 = small van.</summary>
  void MakeCar(float x, float z, int dir, Color col, float speed, Vector4 follow, float yaw = 0, int kind = 0) {
   var b = new Builder(this); var glass = C(Night ? "#33405E" : "#4A6078"); var trim = C("#2E2C38"); var dark = C("#1F1E27");
   float W = .8f, w = W / 2;
   if (kind == 2) { // van: tall box body with a short sloped nose
    b.Prism(new[] { V(-.9f, .14f), V(.86f, .14f), V(.92f, .26f), V(.9f, .44f), V(.62f, .56f), V(-.9f, .56f) }, -w, w, col);
    b.Prism(new[] { V(-.9f, .54f), V(.5f, .54f), V(.22f, .98f), V(-.9f, .98f) }, -w + .02f, w - .02f, col);
    b.Prism(new[] { V(.5f, .58f), V(.56f, .58f), V(.29f, .95f), V(.24f, .95f) }, -w + .045f, w - .045f, glass); // windscreen
    for (int s = -1; s <= 1; s += 2) { b.Box(.22f, .74f, s * (w - .01f), .42f, .28f, .02f, glass); b.Box(-.72f, .44f, s * (w + .005f), .02f, .26f, .01f, trim); }
   } else {
    b.Prism(new[] { V(-.86f, .14f), V(.86f, .14f), V(.91f, .24f), V(.89f, .4f), V(.68f, .48f), V(-.78f, .5f), V(-.9f, .42f), V(-.9f, .24f) }, -w, w, col);
    var cab = kind == 1 ? new[] { V(-.52f, .48f), V(.38f, .48f), V(.06f, .8f), V(-.34f, .8f) } : new[] { V(-.8f, .48f), V(.4f, .48f), V(.06f, .8f), V(-.68f, .8f) };
    b.Prism(cab, -w + .05f, w - .05f, glass);
    float r0 = kind == 1 ? -.36f : -.7f, r1 = .08f; b.Prism(new[] { V(r0, .79f), V(r1, .79f), V(r1 - .04f, .845f), V(r0 + .04f, .845f) }, -w + .04f, w - .04f, col); // roof
    float bp = kind == 1 ? -.1f : -.2f; b.Box(bp, .64f, 0, .07f, .32f, W - .08f, col); // B-pillar
    if (kind == 1) b.Box(-.7f, .51f, 0, .34f, .04f, W - .04f, col); // boot lid
    for (int s = -1; s <= 1; s += 2) { b.Box(bp, .33f, s * (w + .004f), .015f, .26f, .01f, trim); b.Box(.32f, .53f, s * (w + .05f), .09f, .06f, .08f, col); }
   }
   b.Box(.9f, .19f, 0, .09f, .1f, W + .04f, trim); b.Box(-.9f, .19f, 0, .09f, .1f, W + .04f, trim); // bumpers
   for (int s = -1; s <= 1; s += 2) { b.Box(.905f, .33f, s * .27f, .03f, .07f, .15f, C("#FFF3C4"), true); b.Box(-.915f, .36f, s * .28f, .03f, .09f, .13f, C("#E0393E"), true); }
   b.Box(.91f, .3f, 0, .02f, .06f, .3f, dark); // grille
   for (int i = -1; i <= 1; i += 2) for (int j = -1; j <= 1; j += 2) b.Wheel(i * .56f, .17f, j * .36f, .17f, .13f, dark, C("#C9CCD3"), j);
   var t = Add(speed != 0 ? "Car (driving)" : "Car (parked)", b, "Cars", true, true, false); t.position = new Vector3(x, 0, z); t.rotation = Quaternion.Euler(0, (dir > 0 ? 0 : 180) + yaw, 0); Piece(t, follow, false).drive = speed;
  }
  static Vector2 V(float x, float y) => new Vector2(x, y);
  void Tree(GameObject src, float x, float z, float scale, Vector4 follow) {
   if (src == null) return; var (c, fix) = Spawn(src, Group(src == bush ? "Bushes" : "Trees")); c.name = src == bush ? "Bush" : "Tree"; c.SetActive(true); c.transform.position = new Vector3(x, 0, z); c.transform.rotation = Quaternion.Euler(0, R(0, 360), 0); c.transform.localScale = src.transform.lossyScale * scale * fix;
   var rs = c.GetComponentsInChildren<Renderer>(); if (rs.Length > 0) { var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); c.transform.position += Vector3.up * (-.12f - b.min.y); }
   Piece(c.transform, follow, src != bush);
  }
  static NeighborhoodPiece Piece(Transform t, Vector4 f, bool hide) { var p = t.gameObject.AddComponent<NeighborhoodPiece>(); p.followX = new Vector2(f.x, f.y); p.followZ = new Vector2(f.z, f.w); p.hideInFront = hide; return p; }
  Transform Place(Builder b, string n, float x, float z, float yaw, string group, Vector4 follow, bool hide) { var t = Add(n, b, group, true, true, false); t.position = new Vector3(x, 0, z); t.rotation = Quaternion.Euler(0, yaw, 0); Piece(t, follow, hide); return t; }
  void Ground(string n, Builder b, Vector4 follow, string group = "Ground") { var t = Add(n, b, group, true, false, true); Piece(t, follow, false); }
  /// <summary>One object with the builder's mesh. With <paramref name="centre"/> the mesh is moved so the object's pivot sits in its middle.</summary>
  Transform Add(string n, Builder b, string group, bool receive, bool cast, bool centre) {
   var me = b.Build(n); var c = Vector3.zero; if (centre) { c = me.bounds.center; c.y = 0; var v = new List<Vector3>(); me.GetVertices(v); for (int i = 0; i < v.Count; i++) v[i] -= c; me.SetVertices(v); me.RecalculateBounds(); }
   Meshes.Add(me); var go = new GameObject(n); go.transform.SetParent(Group(group), false); go.transform.position = c; go.AddComponent<MeshFilter>().sharedMesh = me; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = me.subMeshCount > 1 ? new[] { Lit, Glow } : new[] { Lit }; r.receiveShadows = receive; r.shadowCastingMode = cast ? ShadowCastingMode.On : ShadowCastingMode.Off; return go.transform;
  }
  Vector2 Uv(Color c) { Color32 k = c; if (!index.TryGetValue(k, out int i)) { i = index.Count % (P * P); index[k] = i; Palette.SetPixel(i % P, i / P, c); } return new Vector2((i % P + .5f) / P, (i / P + .5f) / P); }

  /// <summary>Low-poly shapes with flat normals; colours are palette texels; glowing faces go to a second, unlit submesh.</summary>
  class Builder {
   readonly NeighborhoodKit o; readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); readonly List<Vector2> uv = new List<Vector2>(); readonly List<int> a = new List<int>(), g = new List<int>();
   public Builder(NeighborhoodKit owner) { o = owner; }
   void Face(Vector3 inside, Color c, bool gl, params Vector3[] p) {
    var nn = Vector3.Cross(p[1] - p[0], p[2] - p[0]).normalized; var mid = Vector3.zero; foreach (var q in p) mid += q; mid /= p.Length; bool flip = Vector3.Dot(nn, mid - inside) < 0; if (flip) nn = -nn;
    int k = v.Count; var u = o.Uv(c); foreach (var q in p) { v.Add(q); n.Add(nn); uv.Add(u); } var t = gl ? g : a; for (int i = 1; i < p.Length - 1; i++) { t.Add(k); t.Add(flip ? k + i + 1 : k + i); t.Add(flip ? k + i : k + i + 1); }
   }
   public void Box(float x, float y, float z, float sx, float sy, float sz, Color c, bool gl = false) {
    var m = new Vector3(x, y, z); sx /= 2; sy /= 2; sz /= 2; Vector3 V(int i, int j, int k) => m + new Vector3(i * sx, j * sy, k * sz);
    for (int s = -1; s <= 1; s += 2) { Face(m, c, gl, V(s, -1, -1), V(s, 1, -1), V(s, 1, 1), V(s, -1, 1)); Face(m, c, gl, V(-1, -1, s), V(-1, 1, s), V(1, 1, s), V(1, -1, s)); } Face(m, c, gl, V(-1, 1, -1), V(-1, 1, 1), V(1, 1, 1), V(1, 1, -1));
   }
   public void Cyl(float x, float y, float z, float r, float h, Color c, int k) { var m = new Vector3(x, y, z); var top = new Vector3[k]; for (int i = 0; i < k; i++) { float p = i * 6.2832f / k, q = (i + 1) * 6.2832f / k; Vector3 A = m + new Vector3(Mathf.Cos(p) * r, 0, Mathf.Sin(p) * r), B = m + new Vector3(Mathf.Cos(q) * r, 0, Mathf.Sin(q) * r), U = Vector3.up * h / 2; Face(m, c, false, A - U, A + U, B + U, B - U); top[i] = A + U; } Face(m, c, false, top); }
   public void Cone(float x, float y, float z, float r, float h, Color c, int k) { var m = new Vector3(x, y - .1f, z); var t = new Vector3(x, y + h, z); for (int i = 0; i < k; i++) { float p = i * 6.2832f / k, q = (i + 1) * 6.2832f / k; Face(m, i % 2 == 0 ? c : Color.Lerp(c, Color.white, .35f), false, new Vector3(x + Mathf.Cos(p) * r, y, z + Mathf.Sin(p) * r), t, new Vector3(x + Mathf.Cos(q) * r, y, z + Mathf.Sin(q) * r)); } }
   /// <summary>Tyre around the z axis: bevelled tread (16 sides), dark sidewalls, a light hubcap and a centre nut on the <paramref name="side"/> (+1 / -1) face.</summary>
   public void Wheel(float x, float y, float z, float r, float w, Color tyre, Color hub, int side) {
    const int k = 16; var m = new Vector3(x, y, z); float h = w / 2, bev = w * .22f;
    float[] zs = { -h, -h + bev, h - bev, h }, rs = { r * .84f, r, r, r * .84f }; var ring = new Vector3[4][];
    for (int s = 0; s < 4; s++) { ring[s] = new Vector3[k]; for (int i = 0; i < k; i++) { float p = (i + .5f) * 6.2832f / k; ring[s][i] = m + new Vector3(Mathf.Cos(p) * rs[s], Mathf.Sin(p) * rs[s], zs[s]); } }
    for (int s = 0; s < 3; s++) for (int i = 0; i < k; i++) Face(m, tyre, false, ring[s][i], ring[s][(i + 1) % k], ring[s + 1][(i + 1) % k], ring[s + 1][i]);
    Face(m, tyre, false, ring[0]); Face(m, tyre, false, ring[3]);
    Disc(m + new Vector3(0, 0, side * (h + .004f)), r * .58f, hub, k, m); Disc(m + new Vector3(0, 0, side * (h + .01f)), r * .2f, Color.Lerp(hub, tyre, .55f), 8, m);
   }
   void Disc(Vector3 c, float r, Color col, int k, Vector3 inside) { var p = new Vector3[k]; for (int i = 0; i < k; i++) { float a = (i + .5f) * 6.2832f / k; p[i] = c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0); } Face(inside, col, false, p); }
   /// <summary>Convex side profile (x, y) extruded across z0..z1.</summary>
   public void Prism(Vector2[] pr, float z0, float z1, Color c) {
    int k = pr.Length; var mid = Vector2.zero; foreach (var q in pr) mid += q; mid /= k; var m = new Vector3(mid.x, mid.y, (z0 + z1) / 2);
    var a0 = new Vector3[k]; var a1 = new Vector3[k]; for (int i = 0; i < k; i++) { a0[i] = new Vector3(pr[i].x, pr[i].y, z0); a1[i] = new Vector3(pr[i].x, pr[i].y, z1); }
    Face(m, c, false, a0); Face(m, c, false, a1); for (int i = 0; i < k; i++) Face(m, c, false, a0[i], a0[(i + 1) % k], a1[(i + 1) % k], a1[i]);
   }
   /// <summary>Gable roof (ridge along x) with overhang, plus the wall triangles below it.</summary>
   public void Gable(float x, float y, float z, float w, float h, float d, Color roof, Color wall, float ww, float wd) {
    var m = new Vector3(x, y + h * .2f, z); float a = w / 2, b = d / 2, t = .12f; Vector3 V(float i, float j, float k) => new Vector3(x + i, y + j, z + k);
    for (int s = -1; s <= 1; s += 2) { Face(m, roof, false, V(-a, -.08f, s * b), V(-a, h, 0), V(a, h, 0), V(a, -.08f, s * b)); Face(m, Color.Lerp(roof, Color.white, .15f), false, V(-a, -.08f, s * b), V(-a, -.08f - t, s * b), V(a, -.08f - t, s * b), V(a, -.08f, s * b));
     Face(m, wall, false, V(s * ww / 2, -.02f, -wd / 2), V(s * ww / 2, h * .86f, 0), V(s * ww / 2, -.02f, wd / 2)); for (int q = -1; q <= 1; q += 2) Face(V(0, h * .4f, 0), Color.Lerp(roof, Color.white, .15f), false, V(s * a, -.08f, q * b), V(s * a, h, 0), V(s * a, h - t * 1.6f, 0), V(s * a, -.08f - t, q * b)); }
   }
   /// <summary>One awning stripe, sloping away from the wall at z.</summary>
   public void Slope(float x, float yTop, float yLow, float z, float len, float w, Color c) { var m = new Vector3(x, yLow - .3f, z); float a = w / 2; Face(m, c, false, new Vector3(x - a, yTop, z), new Vector3(x + a, yTop, z), new Vector3(x + a, yLow, z + len), new Vector3(x - a, yLow, z + len)); Face(new Vector3(x, yLow, z), c, false, new Vector3(x - a, yLow, z + len), new Vector3(x + a, yLow, z + len), new Vector3(x + a, yLow - .14f, z + len), new Vector3(x - a, yLow - .14f, z + len)); }
   public Mesh Build(string name) { var m = new Mesh { name = name, indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.subMeshCount = g.Count > 0 ? 2 : 1; m.SetTriangles(a, 0); if (g.Count > 0) m.SetTriangles(g, 1); m.RecalculateBounds(); return m; }
  }
 }
}
