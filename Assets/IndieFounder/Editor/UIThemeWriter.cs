using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using IndieFounder.ThreeD.OS;
using UnityEditor;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>S21: writes the <see cref="UITheme"/> asset into FounderOS.uss (the block between THEME:BEGIN and THEME:END) whenever it is edited,
 /// so the interface — also a game running in the editor — follows the Inspector at once.</summary>
 [InitializeOnLoad]
 public static class UIThemeWriter {
  public const string Uss = "Assets/IndieFounder/Resources/FounderOS/FounderOS.uss", Asset = "Assets/IndieFounder/Resources/FounderOS/UITheme.asset";
  const string Begin = "/* THEME:BEGIN */", End = "/* THEME:END */";
  static UIThemeWriter() { UITheme.Edited = t => { EditorApplication.delayCall -= WriteVoid; EditorApplication.delayCall += WriteVoid; }; }

  [MenuItem("Indie Founder 3D/UI Theme")]
  static void Select() { Selection.activeObject = Ensure(); EditorGUIUtility.PingObject(Selection.activeObject); }

  /// <summary>The theme asset, created with the default look and fonts when missing.</summary>
  public static UITheme Ensure() {
   var t = AssetDatabase.LoadAssetAtPath<UITheme>(Asset); if (t != null) return t;
   t = ScriptableObject.CreateInstance<UITheme>();
   Font F(string n) => AssetDatabase.LoadAssetAtPath<Font>("Assets/IndieFounder/Resources/FounderOS/" + n + ".ttf");
   t.regular = F("Inter-Regular"); t.bold = F("SpaceGrotesk-Bold"); t.heavy = F("SpaceGrotesk-Bold"); t.mono = F("IBMPlexMono-Regular");
   AssetDatabase.CreateAsset(t, Asset); AssetDatabase.SaveAssets(); return t;
  }

  /// <summary>Rewrites the theme block of FounderOS.uss from the asset. Returns true when the file changed.</summary>
  public static bool Write() => Write(AssetDatabase.LoadAssetAtPath<UITheme>(Asset));
  static void WriteVoid() => Write();
  public static bool Write(UITheme t) {
   if (t == null || !File.Exists(Uss)) return false;
   var text = File.ReadAllText(Uss); var block = Block(t, text);
   int b = text.IndexOf(Begin), e = text.IndexOf(End); if (b < 0 || e < b) return false;
   var next = text.Substring(0, b) + block + text.Substring(e + End.Length);
   if (next == text) { UITheme.RaiseChanged(); return false; }
   File.WriteAllText(Uss, next, new UTF8Encoding(false)); AssetDatabase.ImportAsset(Uss); UITheme.RaiseChanged(); return true;
  }
  /// <summary>The generated block: every variable the stylesheet uses, with its value for <paramref name="t"/>.</summary>
  public static string Block(UITheme t, string uss) {
   int e = uss.IndexOf(End); var body = e >= 0 ? uss.Substring(e) : uss;
   var names = Regex.Matches(body, @"var\((--[a-z0-9-]+)\)").Cast<Match>().Select(m => m.Groups[1].Value).Distinct().OrderBy(n => n, System.StringComparer.Ordinal);
   var sb = new StringBuilder(Begin).Append("\n.os-root {\n");
   foreach (var n in names) { var v = t.Value(n); if (v != null) sb.Append("  ").Append(n).Append(": ").Append(v).Append(";\n"); }
   return sb.Append("}\n").Append(End).ToString();
  }
 }
}
