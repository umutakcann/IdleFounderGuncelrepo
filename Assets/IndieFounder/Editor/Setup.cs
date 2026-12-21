using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace IndieFounder.ThreeD {
 public static class Setup {
 [MenuItem("Indie Founder 3D/Create S05 Scene")]
 public static void Create(){if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var cam=new GameObject("Main Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.19f,.23f,.27f);cam.orthographic=true;var light=new GameObject("Sun").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.15f;light.shadows=LightShadows.Soft;RenderSettings.ambientLight=new Color(.55f,.55f,.55f);light.transform.rotation=Quaternion.Euler(45,-35,0);new GameObject("Foundation").AddComponent<Foundation>();System.IO.Directory.CreateDirectory("Assets/IndieFounder/Scenes");const string path="Assets/IndieFounder/Scenes/S05.unity";EditorSceneManager.SaveScene(scene,path);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};PlayerSettings.productName="Indie Founder 3D";PlayerSettings.companyName="Mighthawk Studios";PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.mighthawk.indiefounder3d.prototype");}
 }
}
