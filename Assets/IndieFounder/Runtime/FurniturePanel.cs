using UnityEngine;
using System.Collections.Generic;
using System.Linq;
namespace IndieFounder.ThreeD {
 /// <summary>S06 → S19 PlacementController: keeps the 3D room in sync with the save (or with the Room Builder draft), adopts the
 /// hand-made scene pieces, and draws the editor helpers (grid, reserved areas, selection, ghost with footprint).
 /// Rules live in <see cref="RoomRules"/>; edits go through <see cref="RoomEditSession"/>. UI lives in Founder OS.</summary>
 public class FurniturePanel {
  readonly Dictionary<string, (GameObject go, string key)> live = new Dictionary<string, (GameObject, string)>();
  class SceneHome { public Transform t; public Vector3 pos; public Quaternion rot; public Vector3 center; public int homeRot; }
  readonly Dictionary<string, SceneHome> scene = new Dictionary<string, SceneHome>();
  Transform root, ghost, ghostPlate, zones, selPlate, grid; string ghostKey = "";
  static readonly Color Ok = new Color(.20f, .78f, .55f), Bad = new Color(.92f, .36f, .36f), Zone = new Color(.55f, .2f, .2f), Sel = new Color(.42f, .36f, .91f);

  // ---- editor state (ghost = a piece following the pointer)
  public RoomEditSession Session { get; private set; }
  public bool Editing => Session != null;
  /// <summary>Kept for older callers: true while the Room Builder is open.</summary>
  public bool Placing => Editing;
  public enum GhostKind { None, Inventory, Preview, Drag }
  public GhostKind Ghost { get; private set; }
  public FurnDef GhostDef { get; private set; } public string GhostUid { get; private set; }
  public int GX, GZ, GRot; public string GParent = ""; public int GSlot; public string Why { get; private set; }
  public string Selected => Session?.Selected;
  public void ClearSelection() { if (Session != null) Session.Selected = null; }
  public void Select(string uid) { if (Session != null) Session.Selected = uid; }

  public void BeginEdit(Game g) { if (Session == null) { Session = new RoomEditSession(g); EnsureHelpers(); } }
  /// <summary>Done (commit) or Cancel. Returns the reason when Done is refused (the draft stays open).</summary>
  public string EndEdit(Game g, bool commit) {
   if (Session == null) return null;
   if (commit) { var why = Session.Commit(); if (why != null) return why; Game.Save(g.S); }
   Session = null; EndGhost(); SetHelpers(false); return null;
  }
  public void Cancel() { if (Ghost != GhostKind.None) EndGhost(); }

  // ---------- scene sync
  public void Sync(Game g) {
   if (root == null) root = new GameObject("Furniture").transform;
   var list = Session != null ? Session.Placed : g.S.placed3d;
   var seen = new HashSet<string>(); var keys = new Dictionary<string, string>(); var sceneOn = new HashSet<string>();
   foreach (var p in list.OrderBy(x => Furn3D.Get(x.id)?.layer == FLayer.Surface ? 1 : 0)) {
    var f = Furn3D.Get(p.id); if (f == null) continue;
    bool hidden = Ghost == GhostKind.Drag && (p.uid == GhostUid || p.parent == GhostUid) && f.layer != FLayer.Surface; // the ghost stands in for it while dragging
    if (Ghost == GhostKind.Drag && p.uid == GhostUid) hidden = true;
    string pk = f.layer == FLayer.Surface && keys.TryGetValue(p.parent, out var k0) ? k0 : "";
    string key = p.id + ":" + p.cx + "," + p.cz + "," + p.rot + "," + p.style + "," + p.parent + "," + p.slot + "|" + pk; keys[p.uid] = key;
    if (f.scene != null) { var h = Adopt(f); if (h != null) { sceneOn.Add(f.id); h.t.gameObject.SetActive(!hidden); PoseScene(h, f, p); Tag(h.t.gameObject, p.uid); } continue; }
    seen.Add(p.uid);
    if (live.TryGetValue(p.uid, out var e) && e.key == key && e.go != null) { if (e.go.activeSelf == hidden) e.go.SetActive(!hidden); continue; }
    if (e.go != null) Object.Destroy(e.go);
    var go = new GameObject("Furniture " + f.Name); go.transform.SetParent(root, false);
    var holder = new GameObject("model").transform; holder.SetParent(go.transform, false); FurnitureFactory.Create(p.id, holder);
    Place(go.transform, f, p, list); ApplyStyle(go, p.style); Tag(go, p.uid); go.SetActive(!hidden);
    live[p.uid] = (go, key);
   }
   foreach (var k in live.Keys.ToList()) if (!seen.Contains(k)) { if (live[k].go != null) Object.Destroy(live[k].go); live.Remove(k); }
   foreach (var kv in scene) if (!sceneOn.Contains(kv.Key) && kv.Value.t != null && kv.Value.t.gameObject.activeSelf) kv.Value.t.gameObject.SetActive(false); // stored scene piece
   if (Session != null && Session.Selected != null && Session.Find(Session.Selected) == null) Session.Selected = null;
   // selection marker
   var sp = Session != null && Session.Selected != null && Ghost != GhostKind.Drag ? Session.Placed.FirstOrDefault(p => p.uid == Session.Selected) : null;
   if (sp == null || Furn3D.Get(sp.id).layer == FLayer.Surface) { if (selPlate != null) selPlate.gameObject.SetActive(false); }
   else { if (selPlate == null) selPlate = Plate("Selection", Sel); selPlate.gameObject.SetActive(true); Fit(selPlate, Furn3D.Get(sp.id), sp.cx, sp.cz, sp.rot, .04f, -.06f); }
  }
  /// <summary>World pose of a piece; surface pieces ride on their desk's slot.</summary>
  public static void Place(Transform t, FurnDef f, Placed3D p, IList<Placed3D> list) {
   if (f.layer == FLayer.Surface) {
    var desk = list.FirstOrDefault(o => o.uid == p.parent); var df = desk != null ? Furn3D.Get(desk.id) : null;
    if (df == null) { t.position = new Vector3(0, -50, 0); return; }
    var (x, z) = FurnGrid.Center(df, desk.cx, desk.cz, desk.rot); var rot = Quaternion.Euler(0, desk.rot * 90, 0);
    float wM = df.w * FurnGrid.Cell;
    float sx = df.pc ? ((p.slot + 1.5f) / (df.slots + 1) - .5f) * wM * .8f : ((p.slot + .5f) / Mathf.Max(1, df.slots) - .5f) * wM * .75f; // a built-in PC keeps the middle
    t.position = new Vector3(x, 0, z) + rot * new Vector3(sx, RoomRules.DeskTop, .08f); t.rotation = rot; return;
   }
   Pose(t, f, p.cx, p.cz, p.rot);
  }
  static void Pose(Transform t, FurnDef f, int cx, int cz, int rot) { var (x, z) = FurnGrid.Center(f, cx, cz, rot); t.position = new Vector3(x, 0, z); t.rotation = Quaternion.Euler(0, rot * 90, 0); }
  static void Tag(GameObject go, string uid) {
   var tag = go.GetComponent<FurnTag>() ?? go.AddComponent<FurnTag>(); tag.uid = uid;
   if (go.GetComponentInChildren<Collider>(true) == null) {
    var rs = go.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
    var bc = go.AddComponent<BoxCollider>(); bc.center = go.transform.InverseTransformPoint(b.center); var s = go.transform.InverseTransformVector(b.size); bc.size = new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
   }
  }
  static readonly Color[] StyleTint = { Color.white, new Color(1f, .82f, .66f), new Color(.72f, .84f, 1f), new Color(.55f, .55f, .6f) };
  public static readonly string[] StyleNames = { "Original", "Warm", "Cool", "Dark" };
  static MaterialPropertyBlock mpb;
  public static void ApplyStyle(GameObject go, int style) {
   if (style <= 0) return; mpb ??= new MaterialPropertyBlock(); var tint = StyleTint[style % StyleTint.Length];
   foreach (var r in go.GetComponentsInChildren<Renderer>()) {
    var m = r.sharedMaterial; if (m == null) continue; Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.color : Color.white;
    r.GetPropertyBlock(mpb); mpb.SetColor("_BaseColor", c * tint); mpb.SetColor("_Color", c * tint); r.SetPropertyBlock(mpb);
   }
  }
  // ---- hand-made scene pieces
  SceneHome Adopt(FurnDef f) {
   if (scene.TryGetValue(f.id, out var h)) return h.t != null ? h : null;
   Transform t = null; var parts = f.scene.Split('/');
   foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) { if (r.name != parts[0]) continue; t = r.transform; for (int i = 1; i < parts.Length && t != null; i++) t = t.Find(parts[i]); if (t != null) break; }
   if (t == null) { scene[f.id] = new SceneHome(); return null; }
   var home = Furn3D.SceneLayout.First(p => p.id == f.id); var (x, z) = FurnGrid.Center(f, home.cx, home.cz, home.rot);
   h = new SceneHome { t = t, pos = t.position, rot = t.rotation, center = new Vector3(x, 0, z), homeRot = home.rot }; scene[f.id] = h; return h;
  }
  static void PoseScene(SceneHome h, FurnDef f, Placed3D p) {
   var (x, z) = FurnGrid.Center(f, p.cx, p.cz, p.rot); var turn = Quaternion.Euler(0, (p.rot - h.homeRot) * 90, 0);
   var pos = new Vector3(x, 0, z) + turn * (h.pos - h.center); pos.y = h.pos.y; h.t.position = pos; h.t.rotation = turn * h.rot;
  }

  // ---------- helpers: plates, grid, zones
  static void Fit(Transform plate, FurnDef f, int cx, int cz, int rot, float y, float inset) { var (w, d) = FurnGrid.Size(f, rot); var (x, z) = FurnGrid.Center(f, cx, cz, rot); plate.position = new Vector3(x, y, z); plate.localScale = new Vector3(w * FurnGrid.Cell - inset, .02f, d * FurnGrid.Cell - inset); }
  static Transform Plate(string n, Color c) { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); o.name = n; Object.Destroy(o.GetComponent<Collider>()); var r = o.GetComponent<Renderer>(); r.sharedMaterial = Transparent(c, .55f); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return o.transform; }
  static readonly Dictionary<Color, Material> tmats = new Dictionary<Color, Material>();
  static Material Transparent(Color c, float a) {
   var key = new Color(c.r, c.g, c.b, a); if (tmats.TryGetValue(key, out var m) && m != null) return m;
   var sh = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color"); m = new Material(sh) { color = key, renderQueue = 3100 }; tmats[key] = m; return m;
  }
  int gridSig = -1;
  void EnsureHelpers() {
   int sig = FurnGrid.NX * 1000 + FurnGrid.NZ;
   if (grid != null && gridSig != sig) { Object.Destroy(grid.gameObject); grid = null; if (zones != null) Object.Destroy(zones.gameObject); zones = null; }
   gridSig = sig;
   if (grid == null) {
    grid = new GameObject("Room grid").transform; var mf = grid.gameObject.AddComponent<MeshFilter>(); var mr = grid.gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = Transparent(new Color(.95f, .93f, 1f), .28f); mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    var v = new List<Vector3>(); var idx = new List<int>(); float y = .012f, th = .012f;
    void Quad(Vector3 a, Vector3 b, Vector3 n) { int i = v.Count; v.Add(a - n); v.Add(a + n); v.Add(b + n); v.Add(b - n); idx.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
    float x0 = FurnGrid.Origin, z0 = FurnGrid.Origin, x1 = x0 + FurnGrid.NX * FurnGrid.Cell, z1 = z0 + FurnGrid.NZ * FurnGrid.Cell;
    for (int i = 0; i <= FurnGrid.NX; i++) { float x = x0 + i * FurnGrid.Cell; Quad(new Vector3(x, y, z0), new Vector3(x, y, z1), new Vector3(th, 0, 0)); }
    for (int i = 0; i <= FurnGrid.NZ; i++) { float z = z0 + i * FurnGrid.Cell; Quad(new Vector3(x0, y, z), new Vector3(x1, y, z), new Vector3(0, 0, th)); }
    var mesh = new Mesh(); mesh.SetVertices(v); mesh.SetTriangles(idx, 0); mesh.RecalculateBounds(); mf.sharedMesh = mesh;
   }
   if (zones == null) {
    zones = new GameObject("Reserved zones").transform;
    foreach (var r in FurnGrid.Reserved) { var t = Plate("Keep free: " + r.name, Zone); t.SetParent(zones, true); float ax = FurnGrid.Origin + r.x0 * FurnGrid.Cell, bx = FurnGrid.Origin + r.x1 * FurnGrid.Cell, az = FurnGrid.Origin + r.z0 * FurnGrid.Cell, bz = FurnGrid.Origin + r.z1 * FurnGrid.Cell; t.position = new Vector3((ax + bx) / 2, .02f, (az + bz) / 2); t.localScale = new Vector3(bx - ax - .04f, .01f, bz - az - .04f); t.GetComponent<Renderer>().sharedMaterial = Transparent(Zone, .25f); }
   }
   SetHelpers(true);
  }
  void SetHelpers(bool on) { if (grid != null) grid.gameObject.SetActive(on); if (zones != null) zones.gameObject.SetActive(on); if (!on && selPlate != null) selPlate.gameObject.SetActive(false); }

  // ---------- picking
  public string Pick(Camera cam, Vector2 screen) {
   if (cam == null) return null; var hits = Physics.RaycastAll(cam.ScreenPointToRay(screen), 200f); System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
   foreach (var hit in hits) { var tag = hit.collider.GetComponentInParent<FurnTag>(); if (tag != null) return tag.uid; }
   return null;
  }
  /// <summary>Selects the furniture under the pointer (Room Builder). False when nothing was hit.</summary>
  public bool TrySelect(Camera cam, Vector2 screen) { var uid = Pick(cam, screen); if (uid == null || Session == null || !Session.IsPlaced(uid)) return false; Session.Selected = uid; return true; }

  // ---------- ghost
  public void BeginInventory(Game g, string uid) { var p = Session?.Stored.FirstOrDefault(x => x.uid == uid); if (p == null) return; StartGhost(g, GhostKind.Inventory, Furn3D.Get(p.id), uid); }
  public void BeginPreview(Game g, FurnDef f) { if (Session == null) BeginEdit(g); StartGhost(g, GhostKind.Preview, f, null); }
  public void BeginDrag(Game g, string uid) {
   var p = Session?.Placed.FirstOrDefault(x => x.uid == uid); if (p == null) return; var f = Furn3D.Get(p.id);
   Ghost = GhostKind.Drag; GhostDef = f; GhostUid = uid; GX = p.cx; GZ = p.cz; GRot = p.rot; GParent = p.parent; GSlot = p.slot; Session.Selected = uid; Revalidate(g);
  }
  void StartGhost(Game g, GhostKind k, FurnDef f, string uid) {
   Ghost = k; GhostDef = f; GhostUid = uid; GParent = ""; GSlot = 0;
   var list = Session.Placed;
   if (f.layer == FLayer.Surface) { var desk = list.FirstOrDefault(o => Furn3D.Get(o.id)?.desk == true && RoomRules.FreeSlot(o, list, null) >= 0); if (desk != null) { GParent = desk.uid; GSlot = RoomRules.FreeSlot(desk, list, null); } }
   else if (!FurnGrid.FirstFree(f, list, null, out GX, out GZ, out GRot)) { GRot = 0; (GX, GZ) = FurnGrid.CellFor(f, 0, 0, 0); }
   Revalidate(g);
  }
  public void EndGhost() { Ghost = GhostKind.None; GhostDef = null; GhostUid = null; Why = null; if (ghost != null) Object.Destroy(ghost.gameObject); ghost = null; ghostKey = ""; if (ghostPlate != null) ghostPlate.gameObject.SetActive(false); }
  /// <summary>Moves the ghost to the floor cell (or the desk) under the pointer.</summary>
  public void Hover(Game g, Camera cam, Vector2 screen) {
   if (Ghost == GhostKind.None || cam == null) return; var f = GhostDef;
   if (f.layer == FLayer.Surface) {
    var uid = Pick(cam, screen); var desk = uid != null ? Session.Placed.FirstOrDefault(o => o.uid == uid) : null;
    if (desk != null && Furn3D.Get(desk.id)?.layer == FLayer.Surface) desk = Session.Placed.FirstOrDefault(o => o.uid == desk.parent);
    if (desk != null && Furn3D.Get(desk.id)?.desk == true && desk.uid != GParent) { int s = RoomRules.FreeSlot(desk, Session.Placed, GhostUid); GParent = desk.uid; GSlot = s < 0 ? 0 : s; Revalidate(g); }
    return;
   }
   var ray = cam.ScreenPointToRay(screen); float y = f.layer == FLayer.Wall ? 1.2f : f.layer == FLayer.Ceiling ? 2.4f : 0;
   if (!new Plane(Vector3.up, new Vector3(0, y, 0)).Raycast(ray, out float dist)) return; var w = ray.GetPoint(dist);
   int rot = GRot; var (cx, cz) = FurnGrid.CellFor(f, rot, w.x, w.z);
   if (f.layer == FLayer.Wall) { // snap to the nearest back wall
    float dn = FurnGrid.Origin + FurnGrid.NZ * FurnGrid.Cell - w.z, de = FurnGrid.Origin + FurnGrid.NX * FurnGrid.Cell - w.x; rot = dn <= de ? 0 : 1; (cx, cz) = FurnGrid.CellFor(f, rot, w.x, w.z);
    var (ww, dd) = FurnGrid.Size(f, rot); if (rot == 0) cz = FurnGrid.NZ - dd; else cx = FurnGrid.NX - ww;
   }
   if (cx == GX && cz == GZ && rot == GRot) return; GX = cx; GZ = cz; GRot = rot; Revalidate(g);
  }
  public void RotateGhost(Game g) {
   if (Ghost == GhostKind.None || GhostDef.layer == FLayer.Surface) return; var f = GhostDef; var (x, z) = FurnGrid.Center(f, GX, GZ, GRot);
   int nr = (GRot + 1) % 4; var (cx, cz) = FurnGrid.CellFor(f, nr, x, z); if (f.layer == FLayer.Wall) { int wr = RoomRules.WallRot(f, cx, cz, nr); nr = wr < 0 ? nr % 2 : wr; }
   GRot = nr; GX = cx; GZ = cz; Revalidate(g);
  }
  public void Revalidate(Game g) {
   var f = GhostDef; if (f == null || Session == null) return;
   string ignore = Ghost == GhostKind.Drag ? GhostUid : null;
   Why = (Ghost == GhostKind.Preview ? g.CannotBuy3D(f) : null) ?? Session.Why(f, GX, GZ, GRot, ignore, GParent, GSlot);
   string key = f.id + ":" + GRot;
   if (ghost == null || ghostKey != key) {
    if (ghost != null) Object.Destroy(ghost.gameObject);
    ghost = new GameObject("Placement preview").transform; var holder = new GameObject("model").transform; holder.SetParent(ghost, false); FurnitureFactory.Create(f.id, holder);
    foreach (var c in ghost.GetComponentsInChildren<Collider>()) Object.Destroy(c);
    ghostKey = key; if (ghostPlate == null) ghostPlate = Plate("Placement footprint", Ok);
   }
   var probe = new Placed3D { uid = "?ghost", id = f.id, cx = GX, cz = GZ, rot = GRot, parent = GParent, slot = GSlot };
   Place(ghost, f, probe, Session.Placed); ghost.position += new Vector3(0, .02f, 0);
   if (f.layer == FLayer.Surface) ghostPlate.gameObject.SetActive(false);
   else { ghostPlate.gameObject.SetActive(true); Fit(ghostPlate, f, GX, GZ, GRot, f.layer == FLayer.Ceiling ? .03f : .05f, -.04f); }
   ghostPlate.GetComponent<Renderer>().sharedMaterial = Transparent(Why == null ? Ok : Bad, .6f);
  }
  /// <summary>Drops the ghost: inventory → place, drag → move, preview → buy (separate, permanent) then place. Returns the refusal reason or null.</summary>
  public string ConfirmGhost(Game g, string opId) {
   if (Ghost == GhostKind.None) return null; if (Why != null) return Why; bool ok;
   if (Ghost == GhostKind.Drag) ok = GhostDef.layer == FLayer.Surface ? Session.MoveOnto(GhostUid, GParent, GSlot) : Session.Move(GhostUid, GX, GZ, GRot);
   else if (Ghost == GhostKind.Inventory) ok = Session.Place(GhostUid, GX, GZ, GRot, GParent, GSlot);
   else { var uid = Session.Buy(GhostDef, opId); if (uid == null) return Session.LastError ?? g.S.lastMessage; Game.Save(g.S); ok = Session.Place(uid, GX, GZ, GRot, GParent, GSlot); }
   if (!ok) { Revalidate(g); return Session.LastError; }
   EndGhost(); return null;
  }
 }
}
