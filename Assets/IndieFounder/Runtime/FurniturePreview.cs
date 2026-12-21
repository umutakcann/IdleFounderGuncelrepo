using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>Edit-mode only: shows the starter furniture layout in the Scene view using the furniture prefabs, so the room looks like the game
 /// without pressing Play. Nothing it creates is saved (HideFlags.DontSave), and it removes itself in Play Mode (real furniture comes from the save).</summary>
 [ExecuteAlways]
 public class FurniturePreview : MonoBehaviour {
  void OnEnable() { Clear(); if (Application.isPlaying) return; Build(); }
  void OnDisable() { Clear(); }
  void Clear() { for (int i = transform.childCount - 1; i >= 0; i--) { var c = transform.GetChild(i).gameObject; if (Application.isPlaying) Destroy(c); else DestroyImmediate(c); } }
  void Build() {
   var office = FindFirstObjectByType<OfficeRoot>(); if (office != null && office.removeStarterFurniture) return; // scene design replaces the starter set
   foreach (var p in Furn3D.StarterLayout) {
    var f = Furn3D.Get(p.id); var go = FurnitureFactory.Create(p.id, transform); go.name = "Preview " + f.Name;
    var (x, z) = FurnGrid.Center(f, p.cx, p.cz, p.rot); go.transform.localPosition = new Vector3(x, 0, z); go.transform.localRotation = Quaternion.Euler(0, p.rot * 90, 0);
    foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.DontSave | HideFlags.NotEditable;
   }
  }
 }

 /// <summary>One place that makes a furniture model: the prefab in Resources/IF3D/Furniture/&lt;id&gt; if it exists (editable, swappable art), otherwise the procedural stand-in.</summary>
 public static class FurnitureFactory {
  public const string PrefabPath = "IF3D/Furniture/";
  public static GameObject Create(string id, Transform parent) {
   var prefab = Resources.Load<GameObject>(PrefabPath + id);
   if (prefab != null) { var go = Object.Instantiate(prefab, parent, false); go.transform.localPosition = Vector3.zero; go.transform.localRotation = Quaternion.identity; return go; }
   var root = new GameObject(id); root.transform.SetParent(parent, false); FurnitureVisual.Build(root.transform, id); return root;
  }
 }
}
