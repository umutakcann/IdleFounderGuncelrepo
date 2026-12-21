// Indie Founder 3D — turns the ComfyUI/Hunyuan3D founder model (OBJ + baked texture) into a URP prefab
// and drops a preview copy next to the founder's desk. Menu: Indie Founder 3D/Make Founder Model v1 Prefab.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndieFounder.ThreeD.EditorTools {
 public static class FounderModelV1 {
  const string Dir = "Assets/IndieFounder/Art/Characters/Founder_v1";
  public const float Height = 1.55f;
  [MenuItem("Indie Founder 3D/Make Founder Model v1 Prefab")]
  public static void Make() {
   var obj = AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "/founder.obj");
   if (obj == null) { EditorUtility.DisplayDialog("Founder v1", "founder.obj bulunamadı: " + Dir, "OK"); return; }
   var texPath = Dir + "/founder_albedo.png";
   if (AssetImporter.GetAtPath(texPath) is TextureImporter ti && ti.maxTextureSize != 1024) { ti.maxTextureSize = 1024; ti.SaveAndReimport(); }
   var matPath = Dir + "/M_Founder_v1.mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
   if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, matPath); }
   mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath)); mat.SetColor("_BaseColor", Color.white); mat.SetFloat("_Smoothness", .1f); EditorUtility.SetDirty(mat);

   var root = new GameObject("Founder_v1");
   var inst = (GameObject)PrefabUtility.InstantiatePrefab(obj); inst.transform.SetParent(root.transform, false);
   foreach (var r in inst.GetComponentsInChildren<Renderer>()) r.sharedMaterial = mat;
   var rs = inst.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
   float s = Height / Mathf.Max(.01f, b.size.y); inst.transform.localScale *= s;
   b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
   inst.transform.localPosition -= new Vector3(b.center.x, b.min.y, b.center.z); // feet on the floor, centred
   var prefab = PrefabUtility.SaveAsPrefabAsset(root, Dir + "/Founder_v1.prefab"); Object.DestroyImmediate(root);

   var old = GameObject.Find("Founder Model v1 (preview)"); if (old != null) Object.DestroyImmediate(old);
   var prev = (GameObject)PrefabUtility.InstantiatePrefab(prefab); prev.name = "Founder Model v1 (preview)";
   var office = Object.FindFirstObjectByType<OfficeRoot>();
   Vector3 pos = new Vector3(-1, 0, .2f); Quaternion rot = Quaternion.Euler(0, 180, 0);
   if (office != null && office.founderSeat != null) { var f = office.founderSeat; pos = f.position - f.forward * .75f; pos.y = 0; rot = Quaternion.LookRotation(-new Vector3(f.forward.x, 0, f.forward.z)); }
   prev.transform.SetPositionAndRotation(pos, rot);
   Selection.activeObject = prev; SceneView.lastActiveSceneView?.FrameSelected();
   EditorSceneManager.MarkSceneDirty(prev.scene);
   Debug.Log($"[Founder v1] prefab saved, height {Height} m, preview placed at {pos}");
  }
 }
}
