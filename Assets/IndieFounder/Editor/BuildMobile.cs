using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>Mobile builds. iOS: Unity on Windows can only export an Xcode project; it must be opened and signed on a Mac (Xcode) to run on an iPhone.
 /// Writes a short report to Builds/ios_build_report.txt so the result can be checked without the editor.</summary>
 public static class BuildMobile {
  public const string Version = "0.20.0"; public const int Build = 30;
  static void Common() {
   PlayerSettings.productName = "Indie Founder 3D";
   PlayerSettings.companyName = "Mighthawk Studios";
   PlayerSettings.bundleVersion = Version;
   // landscape only (the HUD and the B1 start screen are designed for 2532×1170 landscape)
   PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
   PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
   PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true;
  }
  /// <summary>Windows test build (the iOS module is not installed in every editor). Report: Builds/win_build_report.txt.</summary>
  [MenuItem("Indie Founder 3D/Build Windows (PC test)")]
  public static void BuildWindows() {
   Common();
   var root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds"));
   var outDir = Path.Combine(root, "Windows"); Directory.CreateDirectory(outDir);
   var scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
   var opts = new BuildPlayerOptions { scenes = scenes, target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, locationPathName = Path.Combine(outDir, "IndieFounder3D.exe"), options = BuildOptions.None };
   var report = BuildPipeline.BuildPlayer(opts);
   var sb = new System.Text.StringBuilder();
   sb.AppendLine("result=" + report.summary.result);
   sb.AppendLine("errors=" + report.summary.totalErrors + " warnings=" + report.summary.totalWarnings);
   sb.AppendLine("time=" + report.summary.totalTime);
   sb.AppendLine("output=" + outDir);
   sb.AppendLine("version=" + Version + " (" + Build + ")");
   foreach (var st in report.steps) foreach (var m in st.messages) if (m.type == LogType.Error || m.type == LogType.Exception) sb.AppendLine("ERR " + st.name + ": " + m.content);
   File.WriteAllText(Path.Combine(root, "win_build_report.txt"), sb.ToString());
   Debug.Log("[BuildMobile] Windows " + report.summary.result + " → " + outDir);
  }
  [MenuItem("Indie Founder 3D/Build iOS (Xcode project)")]
  public static void BuildIOS() {
   Common();
   PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.mighthawk.indiefounder3d");
   PlayerSettings.iOS.buildNumber = Build.ToString();
   PlayerSettings.iOS.targetOSVersionString = "15.0";
   PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
   PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
   PlayerSettings.iOS.requiresFullScreen = true;
   PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
   PlayerSettings.SetArchitecture(NamedBuildTarget.iOS, 1); // ARM64
   var root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds"));
   var outDir = Path.Combine(root, "iOS_Xcode"); Directory.CreateDirectory(root);
   var scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
   var opts = new BuildPlayerOptions { scenes = scenes, target = BuildTarget.iOS, targetGroup = BuildTargetGroup.iOS, locationPathName = outDir, options = BuildOptions.None };
   var report = BuildPipeline.BuildPlayer(opts);
   var sb = new System.Text.StringBuilder();
   sb.AppendLine("result=" + report.summary.result);
   sb.AppendLine("errors=" + report.summary.totalErrors + " warnings=" + report.summary.totalWarnings);
   sb.AppendLine("time=" + report.summary.totalTime);
   sb.AppendLine("output=" + outDir);
   sb.AppendLine("version=" + Version + " (" + Build + ")");
   foreach (var st in report.steps) foreach (var m in st.messages) if (m.type == LogType.Error || m.type == LogType.Exception) sb.AppendLine("ERR " + st.name + ": " + m.content);
   File.WriteAllText(Path.Combine(root, "ios_build_report.txt"), sb.ToString());
   Debug.Log("[BuildMobile] iOS " + report.summary.result + " → " + outDir);
  }
 }
}
