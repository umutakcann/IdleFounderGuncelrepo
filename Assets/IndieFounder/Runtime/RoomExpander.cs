using System.Collections.Generic;
using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S12 room expansion in 3D. The hand-made scene room is 6 × 6 m (x, z in -3..3). Each expansion step moves the right wall (+x)
 /// or the back wall with the window (+z) out by 1 m: wall pieces slide, the walls and floor that run along them stretch, new oak planks fill the
 /// new floor, and props standing against a wall (clock, couch, shelves, door) and the garden behind the window move with it.
 /// Everything is captured once from the scene and re-applied from those originals, so a smaller room (new company) works too.</summary>
 public class RoomExpander {
  const float Edge = 2.98f, Near = 2.7f;
  class Piece { public Transform t; public Vector3 pos, scale; public bool east, north, stretchX, stretchZ; }
  readonly List<Piece> pieces = new List<Piece>();
  readonly List<GameObject> extraPlanks = new List<GameObject>();
  GameObject plank; Transform room, tape; int ex = -1, ez = -1; bool tapeX;

  public int Ex => Mathf.Max(0, ex); public int Ez => Mathf.Max(0, ez);
  /// <summary>Centre of the floor (camera target, walkable area).</summary>
  public Vector3 Center => new Vector3(Ex * .5f, 0, Ez * .5f);
  public Vector2 Size => new Vector2(6 + Ex, 6 + Ez);

  public void Capture(Transform officeRoot) {
   room = officeRoot; if (room == null) return;
   foreach (Transform t in room) {
    var r = t.GetComponent<Renderer>(); if (r == null) continue; var b = r.bounds;
    if (t.name == "Oak plank") { if (plank == null) plank = t.gameObject; continue; }
    bool floor = t.name == "Foundation";
    bool east = !floor && b.min.x > 2.8f, north = !floor && b.min.z > 2.8f;
    var p = new Piece { t = t, pos = t.localPosition, scale = t.localScale, east = east, north = north };
    if (floor) { p.stretchX = p.stretchZ = true; }
    else if (east && b.max.z > Edge) p.stretchZ = true;
    else if (north && b.max.x > Edge) p.stretchX = true;
    if (p.east || p.north || p.stretchX || p.stretchZ) pieces.Add(p);
   }
   // Props that are scene roots (prefabs dropped next to the room) and the garden behind the window.
   foreach (var go in room.gameObject.scene.GetRootGameObjects()) {
    if (go.transform == room || go.GetComponentInChildren<Camera>() != null || go.GetComponentInChildren<Light>() != null) continue;
    if (go.GetComponentInChildren<Animator>() != null) continue;
    if (go.GetComponent<WestWall>() != null || go.GetComponentInChildren<NeighborhoodPiece>(true) != null) continue; // S20: they follow the room themselves
    if (go.name == "Garden") { pieces.Add(new Piece { t = go.transform, pos = go.transform.position, scale = go.transform.localScale, north = true }); continue; }
    var rs = go.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue;
    var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
    if (b.min.y > 3) continue; // ceiling lights
    bool e = b.max.x > Near, n = b.max.z > Near; if (!e && !n) continue;
    pieces.Add(new Piece { t = go.transform, pos = go.transform.position, scale = go.transform.localScale, east = e, north = n });
   }
  }

  /// <summary>Re-applies the room for nx × ny metres. Cheap when nothing changed.</summary>
  public bool Apply(int nx, int ny) {
   int nex = Mathf.Max(0, nx - D.RoomMin), nez = Mathf.Max(0, ny - D.RoomMin);
   if (nex == ex && nez == ez) return false; ex = nex; ez = nez;
   foreach (var p in pieces) {
    if (p.t == null) continue;
    var pos = p.pos; var sc = p.scale;
    if (p.east) pos.x += ex; if (p.north) pos.z += ez;
    // stretch: the piece keeps its south / west end and grows toward the moved wall (scene pieces are unrotated unit cubes)
    if (p.stretchX && p.scale.x > 0.01f) { sc.x = p.scale.x + ex; pos.x += ex * .5f; }
    if (p.stretchZ && p.scale.z > 0.01f) { sc.z = p.scale.z + ez; pos.z += ez * .5f; }
    if (p.t.parent == room) { p.t.localPosition = pos; p.t.localScale = sc; } else { p.t.position = pos; p.t.localScale = sc; }
   }
   foreach (var g in extraPlanks) if (g != null) Object.Destroy(g); extraPlanks.Clear();
   if (plank != null) {
    var b = plank.GetComponent<Renderer>().bounds; float w = b.size.x, d = b.size.z; // 0.5 × 1 m boards
    for (float x = -3 + w * .5f; x < 3 + ex; x += w) for (float z = -3 + d * .5f; z < 3 + ez; z += d) {
     if (x < 3 && z < 3) continue;
     var c = Object.Instantiate(plank, room); c.name = "Oak plank (expansion)";
     c.transform.position = new Vector3(x, plank.transform.position.y, z); extraPlanks.Add(c);
    }
   }
   return true;
  }

  /// <summary>Caution tape wrapped around the wall that is being moved (visible from inside and outside), while construction runs.</summary>
  public void Construction(bool on, string dir) {
   bool x = dir == "x";
   if (!on) { if (tape != null) tape.gameObject.SetActive(false); return; }
   if (tape == null || tapeX != x) { if (tape != null) Object.Destroy(tape.gameObject); tape = BuildTape(); tapeX = x; }
   tape.gameObject.SetActive(true);
   float len = x ? 6 + Ez : 6 + Ex;
   if (x) { tape.rotation = Quaternion.identity; tape.position = new Vector3(2.93f + Ex, 0, -3 + len * .5f); }
   else { tape.rotation = Quaternion.Euler(0, 90, 0); tape.position = new Vector3(-3 + len * .5f, 0, 3 + Ez); }
   float wob = Mathf.Sin(Time.unscaledTime * 2.4f) * .015f;
   foreach (Transform band in tape) { band.localScale = new Vector3(.2f, .11f, len + .02f); }
   if (tape.childCount > 1) { tape.GetChild(0).localPosition = new Vector3(0, 1.2f + wob, 0); tape.GetChild(1).localPosition = new Vector3(0, 2.45f - wob, 0); }
  }
  static Material stripe;
  Transform BuildTape() {
   var root = new GameObject("Construction tape").transform;
   if (stripe == null) {
    var tex = new Texture2D(64, 8) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
    for (int i = 0; i < 64; i++) for (int j = 0; j < 8; j++) tex.SetPixel(i, j, ((i + j) / 8) % 2 == 0 ? new Color(1f, .78f, .1f) : new Color(.08f, .08f, .1f));
    tex.Apply();
    var sh = Shader.Find("Universal Render Pipeline/Unlit"); if (sh == null) sh = Shader.Find("Unlit/Texture");
    stripe = new Material(sh); stripe.mainTexture = tex; stripe.mainTextureScale = new Vector2(4, 1); if (stripe.HasProperty("_BaseMap")) { stripe.SetTexture("_BaseMap", tex); stripe.SetTextureScale("_BaseMap", new Vector2(4, 1)); }
   }
   for (int i = 0; i < 2; i++) {
    var band = GameObject.CreatePrimitive(PrimitiveType.Cube); band.name = "Tape " + i; Object.Destroy(band.GetComponent<Collider>()); band.transform.SetParent(root, false);
    var r = band.GetComponent<Renderer>(); r.sharedMaterial = stripe; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
   }
   return root;
  }
 }
}
