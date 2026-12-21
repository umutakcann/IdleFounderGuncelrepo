using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>Turns the code-built office and furniture into real, editable assets:
 /// • every furniture piece → Assets/IndieFounder/Resources/IF3D/Furniture/&lt;id&gt;.prefab (existing prefabs are kept, so your edits survive)
 /// • the room → Assets/IndieFounder/Prefabs/Office_Garage.prefab, placed in the open scene as "Office"
 /// • a FurniturePreview object so the Scene view shows the starter layout without Play
 /// Colours become material assets in Assets/IndieFounder/Materials/Generated.</summary>
 public static class BakeScene {
  const string FurnDir = "Assets/IndieFounder/Resources/IF3D/Furniture", PrefabDir = "Assets/IndieFounder/Prefabs", MatDir = "Assets/IndieFounder/Materials/Generated";
  static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

  [MenuItem("Indie Founder 3D/Bake Scene Objects && Prefabs")]
  public static void Bake() => Run(false);
  [MenuItem("Indie Founder 3D/Bake Scene Objects && Prefabs (overwrite furniture)")]
  public static void BakeOverwrite() { if (EditorUtility.DisplayDialog("Overwrite furniture prefabs?", "Edits you made to furniture prefabs will be replaced by the code versions.", "Overwrite", "Cancel")) Run(true); }

  static void Run(bool overwrite) {
   if (Application.isPlaying) { Debug.LogWarning("[Bake] Stop Play Mode first."); return; }
   Dirs(FurnDir); Dirs(PrefabDir); Dirs(MatDir); mats.Clear(); int made = 0, kept = 0;
   foreach (var f in Furn3D.All) {
    var path = FurnDir + "/" + f.id + ".prefab";
    if (!overwrite && AssetDatabase.LoadAssetAtPath<GameObject>(path) != null) { kept++; continue; }
    var root = new GameObject(f.id); FurnitureVisual.Build(root.transform, f.id); Persist(root);
    PrefabUtility.SaveAsPrefabAsset(root, path); Object.DestroyImmediate(root); made++;
   }
   // room
   var scene = EditorSceneManager.GetActiveScene();
   var existing = Object.FindFirstObjectByType<OfficeRoot>();
   var roomPath = PrefabDir + "/Office_Garage.prefab";
   if (AssetDatabase.LoadAssetAtPath<GameObject>(roomPath) == null) {
    var r = new GameObject("Office"); OfficeVisual.Build(r.transform); r.AddComponent<OfficeRoot>(); Persist(r);
    PrefabUtility.SaveAsPrefabAsset(r, roomPath); Object.DestroyImmediate(r);
   }
   if (existing == null) { var inst = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(roomPath), scene); inst.name = "Office"; }
   if (Object.FindFirstObjectByType<FurniturePreview>() == null) { var pv = new GameObject("Furniture Preview (editor only)"); pv.tag = "EditorOnly"; pv.AddComponent<FurniturePreview>(); SceneManager_Move(pv, scene); }
   AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
   Debug.Log("[Bake] furniture prefabs: " + made + " made, " + kept + " kept · room: " + roomPath + " · scene saved");
  }
  static void SceneManager_Move(GameObject go, UnityEngine.SceneManagement.Scene s) => UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, s);
  static void Dirs(string p) { if (AssetDatabase.IsValidFolder(p)) return; var parent = System.IO.Path.GetDirectoryName(p).Replace('\\', '/'); Dirs(parent); AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(p)); }
  /// <summary>Replaces runtime-only materials with saved material assets (one per colour), so prefabs keep their colours.</summary>
  static void Persist(GameObject root) {
   foreach (var r in root.GetComponentsInChildren<Renderer>(true)) {
    var m = r.sharedMaterial; if (m == null || AssetDatabase.Contains(m)) continue;
    var key = ColorUtility.ToHtmlStringRGB(m.color);
    if (!mats.TryGetValue(key, out var asset)) {
     var path = MatDir + "/M_" + key + ".mat"; asset = AssetDatabase.LoadAssetAtPath<Material>(path);
     if (asset == null) { asset = new Material(m.shader) { color = m.color, name = "M_" + key }; AssetDatabase.CreateAsset(asset, path); }
     mats[key] = asset;
    }
    r.sharedMaterial = asset;
   }
  }
 }
}
