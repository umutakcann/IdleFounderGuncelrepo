using System;
using UnityEngine;
using UnityEngine.UIElements;
namespace IndieFounder.ThreeD.OS {
 /// <summary>S13 settings sections shared by the in-game Settings app and the start-screen Settings modal (user notes "Ayarlar bölümü"):
 /// language, music + sound volume, graphics quality, optimize mode, display (desktop), exit, and the fixed legal footer at the very bottom.
 /// v0.20 MVP pass: every heading and button speaks both languages, every control does something (the store-account placeholders are gone).</summary>
 public static class SettingsPanel {
  static Label H(VisualElement p, string t) { var l = UI.L(p, t, "h2 set-h"); FounderOS.Black(l); return l; }

  /// <summary>S19 §13: language (English / Türkçe). New S19 screens switch at once; windows rebuild when reopened.</summary>
  public static void Language(VisualElement p) {
   H(p, Loc.T("Language", "Dil")); var r = UI.E(p, "row");
   Button en = null, tr = null;
   void Refresh() { en.EnableInClassList("btn--sel", !Loc.TR); tr.EnableInClassList("btn--sel", Loc.TR); }
   en = UI.B(r, "English", () => { Loc.TR = false; Refresh(); }); tr = UI.B(r, "Türkçe", () => { Loc.TR = true; Refresh(); }); Refresh();
  }
  public static void Audio(VisualElement p) {
   H(p, Loc.T("Sound", "Ses"));
   Volume(p, Loc.T("Music", "Müzik"), GameSettings.Music, v => GameSettings.Music = v);
   Volume(p, Loc.T("Sound effects", "Efektler"), GameSettings.Sound, v => GameSettings.Sound = v);
  }
  static void Volume(VisualElement p, string name, float value, Action<float> set) {
   var r = UI.E(p, "row set-vol"); var l = UI.L(r, name, "set-vol-name"); FounderOS.Bold(l);
   var s = new Slider(0, 100) { value = value * 100 }; s.AddToClassList("slider"); s.AddToClassList("set-vol-slider"); r.Add(s);
   var pct = UI.L(r, Mathf.RoundToInt(value * 100) + "%", "set-vol-pct"); FounderOS.Mono(pct);
   s.RegisterValueChangedCallback(e => { set(e.newValue / 100f); pct.text = Mathf.RoundToInt(e.newValue) + "%"; });
  }

  /// <summary>Graphics quality buttons plus the optimize-mode switch (the switch greys out the quality choice while it is on).</summary>
  public static void Graphics(VisualElement p) {
   H(p, Loc.T("Graphics quality", "Grafik kalitesi"));
   var row = UI.E(p, "row"); var hint = UI.L(p, "", "dim");
   var opt = UI.E(p, "row set-opt");
   string[] names = { Loc.T("Low", "Düşük"), Loc.T("High", "Yüksek"), "Ultra" };
   void Refresh() {
    int cur = GraphicsProfile.Current; bool on = GameSettings.Optimize;
    foreach (var b in row.Children()) { b.EnableInClassList("btn--sel", b.userData is int k && k == cur); b.SetEnabled(!on); }
    hint.text = on ? Loc.T("Optimize mode is on: 30 FPS, no shadows, lower detail. Turn it off to pick a quality.", "Optimize modu açık: 30 FPS, gölge yok, düşük detay. Kalite seçmek için kapatın.") : GraphicsProfile.Hints[cur];
    foreach (var b in opt.Children()) b.EnableInClassList("btn--sel", b.userData is bool v && v == on);
   }
   for (int i = 0; i < GraphicsProfile.Names.Length; i++) { int k = i; var b = UI.B(row, i < names.Length ? names[i] : GraphicsProfile.Names[i], () => { GraphicsProfile.Current = k; Refresh(); }, "btn--small"); b.userData = k; }
   H(p, Loc.T("Optimize mode", "Optimize modu"));
   p.Add(opt); // keep the switch under its heading
   var onB = UI.B(opt, Loc.T("On", "Açık"), () => { GameSettings.Optimize = true; Refresh(); }, "btn--small"); onB.userData = true;
   var offB = UI.B(opt, Loc.T("Off", "Kapalı"), () => { GameSettings.Optimize = false; Refresh(); }, "btn--small"); offB.userData = false;
   UI.L(p, Loc.T("Saves battery and keeps phones and laptops cool.", "Pil tasarrufu sağlar, telefon ve laptopu serin tutar."), "dim");
   Refresh();
  }

  /// <summary>Desktop only: fullscreen or a 1600x900 window (F11 does the same).</summary>
  public static void Display(VisualElement p) {
   if (Application.isMobilePlatform) return;
   H(p, Loc.T("Display", "Ekran"));
   var r = UI.E(p, "row set-opt");
   Button full = null, win = null;
   void Refresh(bool on) { full.EnableInClassList("btn--sel", on); win.EnableInClassList("btn--sel", !on); }
   full = UI.B(r, Loc.T("Fullscreen", "Tam ekran"), () => { GameAudio.SetFullscreen(true); Refresh(true); }, "btn--small");
   win = UI.B(r, Loc.T("Window", "Pencere"), () => { GameAudio.SetFullscreen(false); Refresh(false); }, "btn--small");
   Refresh(GameAudio.Fullscreen);
   UI.L(p, Loc.T("Shortcut: F11", "Kısayol: F11"), "dim");
  }

  /// <summary>In-game: back to the start screen (all platforms) and Quit game (desktop only).</summary>
  public static void Exit(VisualElement p, FounderOS os) {
   H(p, Loc.T("Exit", "Çıkış"));
   var r = UI.E(p, "row");
   UI.B(r, Loc.T("Back to title", "Ana menüye dön"), () => os.Host.BackToTitle(), "btn--small");
   if (GameSettings.CanQuit) UI.B(r, Loc.T("Quit game", "Oyundan çık"), Quit, "btn--small btn--danger");
   UI.L(p, Loc.T("Your company is saved before you leave.", "Çıkmadan önce şirketiniz kaydedilir."), "dim");
  }
  public static void Quit() {
#if UNITY_EDITOR
   UnityEditor.EditorApplication.isPlaying = false;
#else
   Application.Quit();
#endif
  }

  /// <summary>The fixed legal footer at the bottom of every settings screen.</summary>
  public static void Footer(VisualElement p) {
   var f = UI.E(p, "set-footer");
   var c = UI.L(f, GameSettings.Copyright, "set-footer-text"); FounderOS.Bold(c);
   UI.L(f, "Indie Founder 3D " + GameSettings.Version, "set-footer-small");
  }
 }
}