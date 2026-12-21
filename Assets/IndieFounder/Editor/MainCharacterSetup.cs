// Indie Founder 3D — wires appdev's own character ("asil karakter", Tripo + Mixamo FBX) into the scene:
// URP material with its BaseColor texture, a looping "Sitting Idle" Animator, applied to every copy in the open scene.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndieFounder.ThreeD.EditorTools {
 public static class MainCharacterSetup {
  const string Dir = "Assets/asıl karakter";
  [MenuItem("Indie Founder 3D/Setup Main Character (asil karakter)")]
  public static void Run() {
   string sit = Dir + "/Sitting Idle founder.fbx", body = Dir + "/indie founder characther.fbx";
   // 1) looping clip
   if (AssetImporter.GetAtPath(sit) is ModelImporter mi) {
    var clips = mi.clipAnimations.Length > 0 ? mi.clipAnimations : mi.defaultClipAnimations;
    foreach (var c in clips) { c.loopTime = true; c.lockRootPositionXZ = true; c.lockRootHeightY = true; c.lockRootRotation = true; c.keepOriginalPositionY = true; c.keepOriginalPositionXZ = true; c.keepOriginalOrientation = true; }
    mi.clipAnimations = clips; mi.SaveAndReimport();
   }
   // 2) material
   var tex = AssetDatabase.FindAssets("t:Texture2D", new[] { Dir }).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => p.Contains("BaseColor"));
   if (tex != null && AssetImporter.GetAtPath(tex) is TextureImporter ti && ti.maxTextureSize > 2048) { ti.maxTextureSize = 2048; ti.SaveAndReimport(); }
   string matPath = Dir + "/M_MainCharacter.mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
   if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, matPath); }
   if (tex != null) mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(tex));
   mat.SetColor("_BaseColor", Color.white); mat.SetFloat("_Smoothness", .2f); EditorUtility.SetDirty(mat);
   // 3) animator controller
   var clip = AssetDatabase.LoadAllAssetsAtPath(sit).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
   string ctrlPath = Dir + "/MainCharacter.controller";
   AssetDatabase.DeleteAsset(ctrlPath);
   var ac = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
   var st = ac.layers[0].stateMachine.AddState("Sitting Idle"); st.motion = clip; ac.layers[0].stateMachine.defaultState = st;
   // 4) apply to every copy in the open scene
   int n = 0;
   foreach (var go in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Select(t => t.gameObject)) {
    var src = PrefabUtility.GetCorrespondingObjectFromOriginalSource(go);
    if (src == null || !PrefabUtility.IsAnyPrefabInstanceRoot(go)) continue;
    var p = AssetDatabase.GetAssetPath(src); if (p != sit && p != body) continue;
    foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
    var anim = go.GetComponent<Animator>(); if (anim == null) anim = go.AddComponent<Animator>();
    if (p == sit) { anim.runtimeAnimatorController = ac; anim.applyRootMotion = false; }
    EditorUtility.SetDirty(go); n++;
   }
   AssetDatabase.SaveAssets(); EditorSceneManager.MarkAllScenesDirty();
   Debug.Log($"[MainCharacter] clip: {(clip ? clip.name : "none")}, texture: {tex ?? "none"}, applied to {n} object(s) in the scene");
  }
 }
}
