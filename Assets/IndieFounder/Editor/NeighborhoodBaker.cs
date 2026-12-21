using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>S20: writes the street outside the studio and the room's left wall into the open scene as real, editable objects
 /// ("Neighbourhood" and "West wall"). Meshes, the palette and the materials are saved under Generated/Neighbourhood; the trees are prefab
 /// instances of the Anime Trees pack. Running it again replaces both roots (your changes to them are lost), so it asks first.</summary>
 public static class NeighborhoodBaker {
  public const string Dir = "Assets/IndieFounder/Generated/Neighbourhood";

  [MenuItem("Indie Founder 3D/Bake Neighbourhood && West Wall")]
  static void Menu() {
   var s = SceneManager.GetActiveScene();
   bool had = Neighborhood.Find(s) != null; foreach (var go in s.GetRootGameObjects()) had |= go.GetComponent<WestWall>() != null;
   if (had && !EditorUtility.DisplayDialog("Bake Neighbourhood", "\"Neighbourhood\" and \"West wall\" will be rebuilt from scratch. Changes you made to them in the scene are lost.", "Rebuild", "Cancel")) return;
   Bake(s); EditorSceneManager.SaveScene(s); Debug.Log("[Neighbourhood] baked into " + s.path);
  }

  /// <summary>Rebuilds both roots in <paramref name="scene"/> and marks it dirty (the caller saves). Returns the new street root.</summary>
  public static GameObject Bake(Scene scene) {
   foreach (var go in scene.GetRootGameObjects()) if (go.name == Neighborhood.RootName || go.GetComponent<WestWall>() != null) Object.DestroyImmediate(go);
   if (AssetDatabase.IsValidFolder(Dir)) AssetDatabase.DeleteAsset(Dir);
   Folders(Dir);
   var kit = new NeighborhoodKit(Neighborhood.Style) { Spawn = Spawn };
   var root = kit.Build(scene);
   AssetDatabase.CreateAsset(kit.Palette, Dir + "/Palette.asset");
   AssetDatabase.CreateAsset(kit.Lit, Dir + "/Street.mat"); AssetDatabase.CreateAsset(kit.Glow, Dir + "/Street glow.mat");
   var names = new HashSet<string>(); string meshes = Dir + "/Meshes.asset";
   for (int i = 0; i < kit.Meshes.Count; i++) { var m = kit.Meshes[i]; var n = m.name; for (int k = 2; !names.Add(m.name); k++) m.name = n + " " + k; if (i == 0) AssetDatabase.CreateAsset(m, meshes); else AssetDatabase.AddObjectToAsset(m, meshes); }
   // the left wall: frame, art and label colours become materials you can recolour
   Transform office = null; var placed = Object.FindFirstObjectByType<OfficeRoot>(); if (placed != null) office = placed.transform;
   int mat = 0; var wall = WestWall.Build(office, c => { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Wall " + (++mat) }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", .05f); AssetDatabase.CreateAsset(m, Dir + "/West wall " + mat + ".mat"); return m; });
   wall.AddComponent<WestWall>(); if (wall.scene != scene) SceneManager.MoveGameObjectToScene(wall, scene);
   foreach (var t in wall.GetComponentsInChildren<Transform>()) if (t.name.StartsWith("Poster ")) for (int i = 0; i < t.childCount; i++) { var r = t.GetChild(i).GetComponent<Renderer>(); if (r != null && t.GetChild(i).name == "Art") r.sharedMaterial.name = t.name + " art"; }
   Neighborhood.ApplyLighting(Neighborhood.Style); Neighborhood.HideCeilingLights(scene);
   AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); return root;
  }

  /// <summary>Lighter prefabs of the same pack (with LOD levels) for the trees of the old garden: the original models draw every LOD at once.</summary>
  static readonly Dictionary<string, string> Swap = new Dictionary<string, string> { { "AnimeTree_01", "Tree_04" }, { "AnimeTree_08", "Tree_06" }, { "AnimeBush_01", "Bush_01" } };
  /// <summary>Copies a tree into the street as an instance of a pack prefab, so it stays linked to the pack. Returns the scale that gives it the
  /// height the original would have had.</summary>
  static (GameObject, float) Spawn(GameObject src, Transform parent) {
   var asset = PrefabUtility.GetCorrespondingObjectFromOriginalSource(src); if (asset != null && asset.transform.parent != null) asset = null;
   string key = asset != null ? asset.name : src.name; foreach (var k in Swap.Keys) if (key.StartsWith(k)) { key = k; break; }
   if (Swap.TryGetValue(key, out var name)) {
    var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Anime Trees/Prefabs/" + name + ".prefab");
    if (pf != null && asset != null) { float hs = Height(asset) / Mathf.Max(.001f, asset.transform.localScale.y), hp = Height(pf); var g = (GameObject)PrefabUtility.InstantiatePrefab(pf, parent); return (g, hp > .001f ? pf.transform.localScale.y * hs / hp : 1); }
   }
   if (asset != null && PrefabUtility.IsPartOfPrefabAsset(asset)) return ((GameObject)PrefabUtility.InstantiatePrefab(asset, parent), 1);
   return (Object.Instantiate(src, parent), 1);
  }
  /// <summary>Height of the LOD 0 look of an asset (its first LOD's renderers when it has a LOD group).</summary>
  static float Height(GameObject g) {
   var lod = g.GetComponentInChildren<LODGroup>(); var rs = lod != null && lod.lodCount > 0 ? lod.GetLODs()[0].renderers : g.GetComponentsInChildren<Renderer>(); float h = 0;
   foreach (var r in rs) if (r != null) { var f = r.GetComponent<MeshFilter>(); if (f != null && f.sharedMesh != null) h = Mathf.Max(h, f.sharedMesh.bounds.size.y * r.transform.lossyScale.y); }
   return h;
  }
  static void Folders(string path) { var parts = path.Split('/'); var cur = parts[0]; for (int i = 1; i < parts.Length; i++) { var next = cur + "/" + parts[i]; if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]); cur = next; } }
 }
}
