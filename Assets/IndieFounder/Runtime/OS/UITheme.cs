using System;
using System.Globalization;
using UnityEngine;
namespace IndieFounder.ThreeD.OS {
 /// <summary>S21: the look of the whole Founder OS interface in one asset (Resources/FounderOS/UITheme.asset, menu Indie Founder 3D ▸ UI Theme).
 /// Change a colour, the corner roundness, the fonts or the size in the Inspector: in the editor the stylesheet is rewritten at once and a
 /// running game picks it up live. Every shade used by the interface is derived from these few colours.</summary>
 [CreateAssetMenu(menuName = "Indie Founder 3D/UI Theme", fileName = "UITheme")]
 public class UITheme : ScriptableObject {
  public const string ResourcePath = "FounderOS/UITheme";
  [Header("Colours")]
  [Tooltip("Panels, windows, the dock and cards. Lighter and darker steps of it are used for cards, borders and hover.")] public Color panel = Hex("#2A2220");
  [Tooltip("Main text and icons. Dimmer text is this colour, darker.")] public Color text = Hex("#FFF4E4");
  [Tooltip("The darkest colour: text on bright buttons, the loading screen.")] public Color ink = Hex("#1B1411");
  [Tooltip("Accent: the studio badge, selected tabs, level and progress bars.")] public Color accent = Hex("#2F9E8F");
  [Tooltip("Main buttons (New Game, Edit Room, buy) and highlights.")] public Color button = Hex("#F2B53E");
  [Tooltip("Good news: money earned, done goals, high scores.")] public Color good = Hex("#7CC35A");
  [Tooltip("Bad news and danger buttons.")] public Color bad = Hex("#E2593F");
  [Tooltip("Info highlights (current expansion, some badges).")] public Color info = Hex("#59A9D9");
  [Tooltip("How solid the panels are (1 = not see-through).")] [Range(.5f, 1)] public float panelOpacity = .96f;
  [Header("Shape")]
  [Tooltip("Corner roundness of every panel and button. 0 = square, 1 = the original rounding. Round buttons stay round.")] [Range(0, 1.5f)] public float roundness = .55f;
  [Header("Fonts")]
  [Tooltip("Body text.")] public Font regular;
  [Tooltip("Titles, numbers and buttons.")] public Font bold;
  [Tooltip("Big titles.")] public Font heavy;
  [Tooltip("Small technical text (XP, counters).")] public Font mono;
  [Header("Size")]
  [Tooltip("Scales the whole interface.")] [Range(.75f, 1.4f)] public float uiScale = 1;

  /// <summary>Raised after the theme changed and its stylesheet was rewritten (editor), so open screens can refresh.</summary>
  public static event Action Changed;
  public static void RaiseChanged() => Changed?.Invoke();
  /// <summary>Set by the editor tool: called when the asset is edited in the Inspector.</summary>
  public static Action<UITheme> Edited;
  void OnValidate() => Edited?.Invoke(this);

  /// <summary>The theme of the running interface.</summary>
  public static UITheme Current { get; private set; }
  public static UITheme Load() { var t = Resources.Load<UITheme>(ResourcePath); Current = t != null ? t : CreateInstance<UITheme>(); return Current; }
  static Color Hex(string s) { ColorUtility.TryParseHtmlString(s, out var c); return c; }

  /// <summary>USS value of a theme variable: --c-&lt;role&gt;[-l|d&lt;NN&gt;][-a&lt;NN&gt;] or --r-&lt;px&gt;. Null for an unknown name.</summary>
  public string Value(string name) {
   if (name.StartsWith("--r-")) { if (!int.TryParse(name.Substring(4), out int px)) return null; return (px >= 26 ? px : Mathf.RoundToInt(px * roundness)) + "px"; }
   if (!name.StartsWith("--c-")) return null;
   var parts = name.Substring(4).Split('-'); var c = Role(parts[0]); if (c == null) return null; var col = c.Value; float a = 1;
   for (int i = 1; i < parts.Length; i++) {
    var p = parts[i]; if (p.Length < 2 || !int.TryParse(p.Substring(1), out int n)) return null; float k = n / 100f;
    if (p[0] == 'l') col = Color.Lerp(col, Color.white, k); else if (p[0] == 'd') col = Color.Lerp(col, Color.black, k); else if (p[0] == 'a') a = k; else return null;
   }
   if (parts[0] == "surface" && a >= .8f) a = panelOpacity; // the panels themselves; light overlays keep their own opacity
   Color32 o = col; return a >= .995f ? string.Format("#{0:X2}{1:X2}{2:X2}", o.r, o.g, o.b) : string.Format(CultureInfo.InvariantCulture, "rgba({0}, {1}, {2}, {3:0.###})", o.r, o.g, o.b, a);
  }
  Color? Role(string r) {
   switch (r) { case "surface": return panel; case "text": return text; case "ink": return ink; case "brand": return accent; case "action": return button; case "good": return good; case "bad": return bad; case "info": return info; }
   return null;
  }

  [ContextMenu("Preset: Espresso (default)")] void Espresso() { panel = Hex("#2A2220"); text = Hex("#FFF4E4"); ink = Hex("#1B1411"); accent = Hex("#2F9E8F"); button = Hex("#F2B53E"); good = Hex("#7CC35A"); bad = Hex("#E2593F"); info = Hex("#59A9D9"); panelOpacity = .96f; roundness = .55f; OnValidate(); }
  [ContextMenu("Preset: Original (purple glass)")] void Original() { panel = Hex("#141B2B"); text = Hex("#F8FAFC"); ink = Hex("#0B0F1A"); accent = Hex("#6C5CE7"); button = Hex("#FFB347"); good = Hex("#22C55E"); bad = Hex("#EF4444"); info = Hex("#38BDF8"); panelOpacity = .9f; roundness = 1; OnValidate(); }
  [ContextMenu("Preset: Forest")] void Forest() { panel = Hex("#1F2A24"); text = Hex("#F1F5E9"); ink = Hex("#121A15"); accent = Hex("#D9764A"); button = Hex("#E8C547"); good = Hex("#8CCB5E"); bad = Hex("#E05D4B"); info = Hex("#6FB3C8"); panelOpacity = .95f; roundness = .4f; OnValidate(); }
 }
}
