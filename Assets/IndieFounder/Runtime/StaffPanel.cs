using UnityEngine;
using System.Collections.Generic;
namespace IndieFounder.ThreeD {
 /// <summary>S19 Living Office (§09–§10): every employee walks (office NavMesh, around furniture) to the workstation the
 /// WorkstationManager gave them, sits and types. Without a station they wait near the door working from a laptop (half speed).
 /// While the Room Builder is open everyone freezes; paths are recomputed after Done.</summary>
 public class StaffPanel {
  // kept for OfficeRoot compatibility (S05 scene settings)
  public static bool BuildDesk = true; public static Vector3 Seat = OfficeRoot.DefaultStaffSeat; public static Quaternion SeatRot = Quaternion.identity; public static bool HasSeat = true;
  readonly Dictionary<string, FounderVisual> actors = new Dictionary<string, FounderVisual>();
  readonly Dictionary<string, string> spot = new Dictionary<string, string>();
  public static string StatusOf(Game g, Employee e) => g.StationMap.ContainsKey(e.id) ? "At a workstation" : "Waiting for a desk (laptop, 50%)";
  public void Sync(Game game, bool paused, float dt, bool frozen) {
   if (game == null) return;
   var map = game.StationMap; var keep = new HashSet<string>();
   int waitIdx = 0;
   foreach (var e in game.S.staff) {
    keep.Add(e.id);
    if (!actors.TryGetValue(e.id, out var actor) || actor == null) { actor = new GameObject("Employee " + e.look.name).AddComponent<FounderVisual>(); actor.Init(); actor.ApplyLook(e.look); actors[e.id] = actor; spot[e.id] = null; }
    string key; Vector3 pos; Quaternion rot; bool sit;
    if (map.TryGetValue(e.id, out var st)) {
     var sf = Furn3D.Get(st.seat.id); var df = Furn3D.Get(st.desk.id);
     var (sx, sz) = FurnGrid.Center(sf, st.seat.cx, st.seat.cz, st.seat.rot); var (dx, dz) = FurnGrid.Center(df, st.desk.cx, st.desk.cz, st.desk.rot);
     pos = new Vector3(sx, 0, sz); var face = new Vector3(dx - sx, 0, dz - sz); if (Mathf.Abs(face.x) > Mathf.Abs(face.z)) face.z = 0; else face.x = 0;
     rot = Quaternion.LookRotation(face.sqrMagnitude > .001f ? face.normalized : Vector3.forward); sit = true; key = "st:" + st.seat.uid + st.seat.cx + "," + st.seat.cz + "," + st.seat.rot + "|" + st.desk.cx + "," + st.desk.cz + "," + st.desk.rot;
    } else {
     var door = FurnGrid.Reserved[1]; float zTop = FurnGrid.Origin + door.z1 * FurnGrid.Cell;
     pos = new Vector3(FurnGrid.Origin + .45f + (waitIdx % 3) * .45f, 0, zTop - 1.3f - (waitIdx / 3) * .5f); rot = Quaternion.Euler(0, 160, 0); sit = false; key = "wait:" + waitIdx + ":" + FurnGrid.NZ; waitIdx++;
    }
    if (spot[e.id] != key) { bool first = spot[e.id] == null; spot[e.id] = key; actor.CanSit = sit; if (first) actor.ConfigureDesk(pos, rot); else actor.Retarget(pos, rot); }
    bool working = game.TeamWorking && e.role == "dev" || game.Developing && e.role != "dev";
    actor.Step(working, paused || frozen, dt);
   }
   var drop = new List<string>(); foreach (var kv in actors) if (!keep.Contains(kv.Key)) { if (kv.Value != null) Object.Destroy(kv.Value.gameObject); drop.Add(kv.Key); }
   foreach (var id in drop) { actors.Remove(id); spot.Remove(id); }
  }
  public void Clear() { foreach (var a in actors.Values) if (a != null) Object.Destroy(a.gameObject); actors.Clear(); spot.Clear(); }
 }
}
