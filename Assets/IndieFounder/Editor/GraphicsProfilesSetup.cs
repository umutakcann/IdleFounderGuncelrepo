using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>Creates the three quality levels the runtime GraphicsProfile switches between:
 /// Mobile (Low: full resolution, MSAA 2x) · PC (High: 1.0, MSAA 4x) · Ultra (1.0, MSAA 4x, 4K shadows). No level renders below full resolution: that made the picture look pixelated.</summary>
 public static class GraphicsProfilesSetup {
  const string PC = "Assets/Settings/PC_RPAsset.asset", Ultra = "Assets/Settings/Ultra_RPAsset.asset";
  [MenuItem("Indie Founder 3D/Setup Graphics Profiles (Low-High-Ultra)")]
  public static void Run() {
   if (AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Ultra) == null) AssetDatabase.CopyAsset(PC, Ultra);
   var pc = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PC);
   var ul = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Ultra);
   var mo = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset"); if (mo != null) { mo.renderScale = 1f; mo.msaaSampleCount = 2; EditorUtility.SetDirty(mo); }
   pc.renderScale = 1f; ul.renderScale = 1f; pc.msaaSampleCount = 4; ul.msaaSampleCount = 4; ul.shadowDistance = Mathf.Max(ul.shadowDistance, 40);
   EditorUtility.SetDirty(pc); EditorUtility.SetDirty(ul);
   var qs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
   var arr = qs.FindProperty("m_QualitySettings"); int pcIdx = -1, ultraIdx = -1;
   for (int i = 0; i < arr.arraySize; i++) { var n = arr.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue; if (n == "PC") pcIdx = i; if (n == "Ultra") ultraIdx = i; }
   if (pcIdx < 0) { Debug.LogError("[Profiles] PC quality level not found"); return; }
   if (ultraIdx < 0) { arr.InsertArrayElementAtIndex(pcIdx); ultraIdx = arr.arraySize - 1; arr.MoveArrayElement(pcIdx + 1, ultraIdx); }
   var u = arr.GetArrayElementAtIndex(ultraIdx);
   u.FindPropertyRelative("name").stringValue = "Ultra";
   u.FindPropertyRelative("customRenderPipeline").objectReferenceValue = ul;
   // every profile must exist on every platform (PC / Ultra were excluded on iPhone + Android, so phones stayed at 80% resolution)
   for (int i = 0; i < arr.arraySize; i++) { var ex = arr.GetArrayElementAtIndex(i).FindPropertyRelative("excludedTargetPlatforms"); if (ex != null) ex.ClearArray(); }
   qs.ApplyModifiedProperties();
   AssetDatabase.SaveAssets();
   Debug.Log("[Profiles] quality levels: " + string.Join(", ", QualitySettings.names));
  }
 }
}
