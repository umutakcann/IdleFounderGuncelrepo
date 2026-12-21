using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace IndieFounder.ThreeD {
 /// <summary>S13 wall cut-away (user note: "odayı döndürebilmeli, dönüş açısı kötü"). The room has two walls: the right one (+x) and the
 /// back one with the window (+z). The camera may now orbit the whole way round; when it is behind a wall that wall is drawn
 /// "shadows only", so it still lights the room the same way but no longer blocks the view. Baseboards stay as a low outline.
 /// Things hung on the wall (clock, shelves, door, window) hide with it; furniture standing on the floor (couch) stays.</summary>
 public class WallCutaway {
  class Item { public Renderer r; public ShadowCastingMode mode; }
  readonly List<Item> east = new List<Item>(), north = new List<Item>(), garden = new List<Item>();
  bool gardenOff;
  bool eastCut, northCut;
  public bool EastCut => eastCut; public bool NorthCut => northCut;

  public void Capture(Transform officeRoot) {
   east.Clear(); north.Clear(); garden.Clear(); if (officeRoot == null) return;
   foreach (Transform t in officeRoot) {
    var r = t.GetComponent<Renderer>(); if (r == null || t.name == "Foundation" || t.name.StartsWith("Oak plank")) continue;
    var b = r.bounds; if (b.max.y < .3f) continue; // baseboards stay as the outline
    if (b.min.x > 2.8f) Add(east, t); else if (b.min.z > 2.8f) Add(north, t);
   }
   foreach (var go in officeRoot.gameObject.scene.GetRootGameObjects()) {
    if (go.name == "Garden") { foreach (var gr in go.GetComponentsInChildren<Renderer>(true)) garden.Add(new Item { r = gr, mode = ShadowCastingMode.Off }); continue; }
    if (go.transform == officeRoot) continue;
    if (go.GetComponent<WestWall>() != null || go.GetComponentInChildren<NeighborhoodPiece>(true) != null) continue; // S20: they cut themselves away
    if (go.GetComponentInChildren<Camera>() != null || go.GetComponentInChildren<Light>() != null || go.GetComponentInChildren<Animator>() != null) continue;
    var rs = go.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue;
    var b = rs[0].bounds; foreach (var x in rs) b.Encapsulate(x.bounds);
    if (b.min.y > 3) continue; // ceiling lights
    bool door = go.name.Contains("Door"); // doors stand in the wall line
    bool floorPiece = b.min.y < .05f && b.size.y > .8f && !door; // S17: a slim shelf standing on the floor stays visible like the couch
    bool onWallE = b.max.x > 2.7f && (door || b.min.y > .25f || (b.size.x < .3f && !floorPiece)), onWallN = b.max.z > 2.7f && (door || b.min.y > .25f || (b.size.z < .3f && !floorPiece));
    if (onWallE) Add(east, go.transform); else if (onWallN) Add(north, go.transform);
   }
  }
  static void Add(List<Item> list, Transform t) { foreach (var r in t.GetComponentsInChildren<Renderer>(true)) list.Add(new Item { r = r, mode = r.shadowCastingMode }); }

  /// <summary>offset = camera position − look target. A wall is cut when the camera sits clearly on its outer side (with hysteresis so it does not flicker).</summary>
  public void Step(Vector3 offset, bool enabled) {
   var h = new Vector2(offset.x, offset.z); float len = Mathf.Max(.001f, h.magnitude); float sx = h.x / len, sz = h.y / len;
   bool e = enabled && (eastCut ? sx > .12f : sx > .25f), n = enabled && (northCut ? sz > .12f : sz > .25f);
   if (e != eastCut) { eastCut = e; Set(east, e); }
   if (n != northCut) { northCut = n; Set(north, n); }
   // the garden is only seen through the window; with a wall cut away its portal would leak around the room, so it hides
   bool g = eastCut || northCut; if (g != gardenOff) { gardenOff = g; Set(garden, g); }
  }
  static void Set(List<Item> list, bool cut) {
   foreach (var i in list) {
    if (i.r == null) continue;
    if (i.mode == ShadowCastingMode.Off) i.r.forceRenderingOff = cut; // never cast a shadow before: just hide it
    else i.r.shadowCastingMode = cut ? ShadowCastingMode.ShadowsOnly : i.mode;
   }
  }
 }
}
