// Indie Founder 3D — imports Kenney "Mini Characters" (CC0) and turns them into game-ready character prefabs:
// URP material, one shared Animator (idle / walk / sit / emote + an arms-only "typing" layer), height normalised to the office scale.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace IndieFounder.ThreeD.EditorTools {
 public class KenneyCharacterImport : AssetPostprocessor {
  public const string Dir = "Assets/ThirdParty/KenneyMiniCharacters";
  static readonly string[] Loops = { "idle", "walk", "sprint", "sit", "holding-both", "holding-right", "holding-left", "crouch", "drive" };
  void OnPreprocessModel() {
   if (!assetPath.StartsWith(Dir)) return;
   var mi = (ModelImporter)assetImporter;
   mi.animationType = ModelImporterAnimationType.Generic; mi.importAnimation = true;
   mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importCameras = false; mi.importLights = false;
  }
  void OnPreprocessAnimation() {
   if (!assetPath.StartsWith(Dir)) return;
   var mi = (ModelImporter)assetImporter; var clips = mi.defaultClipAnimations;
   foreach (var c in clips) { var n = Short(c.name); c.name = n; c.loopTime = Loops.Contains(n); }
   mi.clipAnimations = clips;
  }
  public static string Short(string n) { int i = n.LastIndexOf('|'); return i >= 0 ? n.Substring(i + 1) : n; }
 }

 public static class KenneyCharacterSetup {
  const string Out = "Assets/IndieFounder/Resources/IF3D/Characters";
  public const float Height = 1.3f; // office scale: desk top is 0.76 m
  public static readonly string[] Office = { "character-female-a", "character-female-b", "character-female-c", "character-female-d", "character-female-e", "character-female-f",
   "character-male-a", "character-male-b", "character-male-c", "character-male-d", "character-male-e", "character-male-f", "character-male-g", "character-worker" };

  [MenuItem("Indie Founder 3D/Setup Characters (Kenney Mini)")]
  public static void Setup() {
   const string Dir = KenneyCharacterImport.Dir;
   Directory.CreateDirectory(Out); AssetDatabase.Refresh();
   foreach (var f in Directory.GetFiles(Dir, "*.fbx")) AssetDatabase.ImportAsset(f.Replace('\\', '/'), ImportAssetOptions.ForceUpdate);

   var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + "/Textures/colormap.png");
   string matPath = Out + "/M_KenneyCharacters.mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
   if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, matPath); }
   mat.SetTexture("_BaseMap", tex); mat.SetColor("_BaseColor", Color.white); mat.SetFloat("_Smoothness", .15f); EditorUtility.SetDirty(mat);

   string src = Dir + "/character-female-a.fbx";
   var clips = AssetDatabase.LoadAllAssetsAtPath(src).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToArray();
   AnimationClip Clip(string n) => clips.FirstOrDefault(c => KenneyCharacterImport.Short(c.name) == n);
   Debug.Log("[Characters] clips: " + string.Join(", ", clips.Select(c => c.name)));

   // Arms-only mask for the typing layer
   var model = AssetDatabase.LoadAssetAtPath<GameObject>(src); var tmp = Object.Instantiate(model);
   var mask = new AvatarMask(); mask.AddTransformPath(tmp.transform, true);
   for (int i = 0; i < mask.transformCount; i++) { var p = mask.GetTransformPath(i); mask.SetTransformActive(i, p.EndsWith("arm-left") || p.EndsWith("arm-right")); }
   Object.DestroyImmediate(tmp);
   string maskPath = Out + "/ArmsMask.mask"; AssetDatabase.DeleteAsset(maskPath); AssetDatabase.CreateAsset(mask, maskPath);

   string ctrlPath = Out + "/CharacterAnimator.controller"; AssetDatabase.DeleteAsset(ctrlPath);
   var ac = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
   ac.AddParameter("State", AnimatorControllerParameterType.Int);
   var sm = ac.layers[0].stateMachine;
   string[] states = { "idle", "walk", "sit", "emote-yes", "interact-right" }; // State = index
   for (int i = 0; i < states.Length; i++) {
    var st = sm.AddState(states[i]); st.motion = Clip(states[i]); if (i == 0) sm.defaultState = st;
    var t = sm.AddAnyStateTransition(st); t.AddCondition(AnimatorConditionMode.Equals, i, "State"); t.hasExitTime = false; t.duration = .15f; t.canTransitionToSelf = false;
   }
   ac.AddLayer("Arms");
   var layers = ac.layers; layers[1].avatarMask = mask; layers[1].defaultWeight = 0;
   var type = layers[1].stateMachine.AddState("type"); type.motion = Clip("holding-both"); layers[1].stateMachine.defaultState = type;
   ac.layers = layers;

   int made = 0;
   foreach (var id in Office) {
    var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "/" + id + ".fbx"); if (fbx == null) continue;
    var root = new GameObject(id);
    var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx); inst.transform.SetParent(root.transform, false);
    foreach (var r in inst.GetComponentsInChildren<Renderer>()) { r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray(); }
    var rs = inst.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
    // Kenney FBX already faces +Z (same as the game characters)
    inst.transform.localScale *= Height / Mathf.Max(.01f, b.size.y);
    var anim = inst.GetComponent<Animator>(); if (anim == null) anim = inst.AddComponent<Animator>();
    anim.runtimeAnimatorController = ac; anim.applyRootMotion = false; anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
    PrefabUtility.SaveAsPrefabAsset(root, Out + "/" + id + ".prefab"); Object.DestroyImmediate(root); made++;
   }
   AssetDatabase.SaveAssets();
   Debug.Log($"[Characters] {made} character prefabs in {Out}");
  }
 }
}
