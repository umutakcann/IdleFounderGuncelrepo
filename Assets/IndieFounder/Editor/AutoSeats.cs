// Indie Founder 3D — finds the chairs you placed in the scene and turns them into seats for the founder / employee,
// facing the nearest computer or desk. Menu: Indie Founder 3D/Auto Seats From Chairs.
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndieFounder.ThreeD.EditorTools {
 public static class AutoSeats {
  static readonly string[] Parts = { "seat", "back", "stem", "base", "leg", "wheel", "arm" };
  static readonly string[] DeskWords = { "pc", "monitor", "computer", "laptop", "desk", "keyboard" };

  [MenuItem("Indie Founder 3D/Auto Seats From Chairs")]
  public static void Run() {
   var office = Object.FindFirstObjectByType<OfficeRoot>();
   if (office == null) { EditorUtility.DisplayDialog("Auto Seats", "Sahnede Office (OfficeRoot) yok. Önce 'Bake Scene Objects & Prefabs' çalıştır.", "OK"); return; }
   var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
    .Where(t => t.GetComponentInParent<FurniturePreview>() == null && t.GetComponentInParent<FounderVisual>() == null).ToArray();
   bool IsChair(Transform t) { var n = t.name.ToLowerInvariant(); return n.Contains("chair") && !Parts.Any(p => n.Contains(p)) && t.GetComponentsInChildren<Renderer>().Length > 0; }
   var chairs = all.Where(IsChair).Where(t => { for (var p = t.parent; p != null; p = p.parent) if (IsChair(p)) return false; return true; }).ToList();
   var desks = all.Where(t => { var n = t.name.ToLowerInvariant(); return DeskWords.Any(w => n.Contains(w)) && !IsChair(t) && t.GetComponent<Renderer>() != null; }).ToList();
   if (chairs.Count == 0) { EditorUtility.DisplayDialog("Auto Seats", "Adında 'chair' geçen bir sandalye bulamadım.", "OK"); return; }
   Vector3 C(Transform t) { var rs = t.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b.center; }
   float DeskDist(Transform ch) => desks.Count == 0 ? 99 : desks.Min(d => Flat(C(d) - C(ch)).magnitude);
   chairs = chairs.OrderBy(DeskDist).ToList();
   Transform Make(string name, Transform chair) {
    var old = office.transform.Find(name); if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
    var go = new GameObject(name); Undo.RegisterCreatedObjectUndo(go, "Auto Seats"); go.transform.SetParent(office.transform, true);
    var c = C(chair); go.transform.position = new Vector3(c.x, 0, c.z);
    var desk = desks.OrderBy(d => Flat(C(d) - c).magnitude).FirstOrDefault();
    var fwd = desk != null ? Flat(C(desk) - c) : chair.forward; if (fwd.sqrMagnitude < .0001f) fwd = Vector3.forward;
    go.transform.rotation = Quaternion.LookRotation(fwd.normalized, Vector3.up);
    return go.transform;
   }
   Undo.RecordObject(office, "Auto Seats");
   office.founderSeat = Make("Founder Seat", chairs[0]);
   if (chairs.Count > 1) office.staffSeat = Make("Staff Seat", chairs[1]);
   EditorUtility.SetDirty(office); EditorSceneManager.MarkSceneDirty(office.gameObject.scene);
   Debug.Log($"[Seats] founder -> {chairs[0].name}" + (chairs.Count > 1 ? $", staff -> {chairs[1].name}" : " (no second chair: employee uses the default spot)"));
   Selection.activeObject = office.founderSeat.gameObject;
  }
  static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);
 }
}
