using System.IO;
using System.Text.RegularExpressions;
using IndieFounder.ThreeD.EditorTools;
using IndieFounder.ThreeD.OS;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTests {
 public class S21UIThemeTests {
  static UITheme Theme() { var t = ScriptableObject.CreateInstance<UITheme>(); t.text = Color.white; t.panel = new Color(.2f, .2f, .2f); t.accent = Color.red; t.roundness = .5f; t.panelOpacity = .9f; return t; }
  [Test] public void VariablesFollowTheThemeColours() {
   var t = Theme();
   Assert.AreEqual("#FF0000", t.Value("--c-brand"));
   Assert.AreEqual("#FF8080", t.Value("--c-brand-l50"), "half way to white");
   Assert.AreEqual("#800000", t.Value("--c-brand-d50"), "half way to black");
   Assert.AreEqual("rgba(255, 255, 255, 0.08)", t.Value("--c-text-a08"));
   Assert.AreEqual("rgba(51, 51, 51, 0.9)", t.Value("--c-surface-a94"), "panels take the theme's opacity");
   Assert.AreEqual("rgba(51, 51, 51, 0.5)", t.Value("--c-surface-a50"), "light overlays keep theirs");
   Assert.IsNull(t.Value("--c-nope")); Assert.IsNull(t.Value("--x"));
   Object.DestroyImmediate(t);
  }
  [Test] public void RoundnessScalesCornersButRoundButtonsStayRound() {
   var t = Theme(); Assert.AreEqual("7px", t.Value("--r-14")); Assert.AreEqual("26px", t.Value("--r-26")); t.roundness = 0; Assert.AreEqual("0px", t.Value("--r-18")); Object.DestroyImmediate(t);
  }
  /// <summary>The stylesheet has no loose colours left and its theme block defines every variable it uses, for the saved theme asset.</summary>
  [Test] public void StylesheetIsFullyThemed() {
   var theme = AssetDatabase.LoadAssetAtPath<UITheme>(UIThemeWriter.Asset); Assert.IsNotNull(theme, "UITheme.asset");
   var uss = File.ReadAllText(UIThemeWriter.Uss); int end = uss.IndexOf("/* THEME:END */"); Assert.Greater(end, 0);
   var rules = Regex.Replace(uss.Substring(end), @"/\*[\s\S]*?\*/", "");
   Assert.AreEqual(0, Regex.Matches(rules, "#[0-9A-Fa-f]{6}").Count, "hex colours outside the theme block");
   foreach (Match m in Regex.Matches(rules, @"rgba\(([^)]*)\)")) StringAssert.StartsWith("0,0,0,", m.Groups[1].Value.Replace(" ", ""), "only black shadows and transparent stay literal");
   Assert.AreEqual(UIThemeWriter.Block(theme, uss), uss.Substring(uss.IndexOf("/* THEME:BEGIN */"), end + "/* THEME:END */".Length - uss.IndexOf("/* THEME:BEGIN */")), "theme block is up to date with UITheme.asset");
  }
 }
}
