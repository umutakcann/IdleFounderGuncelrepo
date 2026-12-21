using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S13 player settings kept in PlayerPrefs: sound and music volume, optimize mode. Music plays Resources/FounderOS/Music/theme
 /// on a loop when that clip exists (slot for the soundtrack); sound volume drives every other AudioSource the game owns.</summary>
 public static class GameSettings {
  const string KSound = "IF3D.sound", KMusic = "IF3D.music", KOpt = "IF3D.optimize";
  public const string Copyright = "© 2026 Mighthawk Studios. All rights reserved.";
  public static string Version => "v" + Application.version;
  public static event System.Action Changed;
  public static float Sound { get => PlayerPrefs.GetFloat(KSound, .8f); set { PlayerPrefs.SetFloat(KSound, Mathf.Clamp01(value)); PlayerPrefs.Save(); Changed?.Invoke(); } }
  public static float Music { get => PlayerPrefs.GetFloat(KMusic, .6f); set { PlayerPrefs.SetFloat(KMusic, Mathf.Clamp01(value)); PlayerPrefs.Save(); Changed?.Invoke(); } }
  /// <summary>Optimize mode: overrides the graphics profile with the cheapest settings (30 FPS, no shadows, low detail) to save battery and heat.</summary>
  public static bool Optimize { get => PlayerPrefs.GetInt(KOpt, 0) == 1; set { PlayerPrefs.SetInt(KOpt, value ? 1 : 0); PlayerPrefs.Save(); GraphicsProfile.Apply(); Changed?.Invoke(); } }
  /// <summary>True on platforms where an app may close itself (desktop). iOS apps must not quit themselves (App Store guideline), so mobile only gets "Back to title".</summary>
  public static bool CanQuit => !Application.isMobilePlatform && Application.platform != RuntimePlatform.WebGLPlayer;
 }

 /// <summary>Owns the music source and keeps every AudioSource under the game root at the chosen volumes.</summary>
 public class GameAudio : MonoBehaviour {
  AudioSource music; AudioSource[] sfx;
  public static GameAudio Create(Transform parent, params AudioSource[] soundSources) {
   var go = new GameObject("Game Audio"); go.transform.SetParent(parent, false);
   var a = go.AddComponent<GameAudio>(); a.sfx = soundSources;
   var clip = Resources.Load<AudioClip>("FounderOS/Music/theme");
   // v0.20: the soundtrack (lo-fi theme, MP3 streamed from disk) loops from the start screen on; no synthesized fallback any more
   if (clip != null) { a.music = go.AddComponent<AudioSource>(); a.music.clip = clip; a.music.loop = true; a.music.playOnAwake = false; a.music.priority = 0; a.music.Play(); }
   else Debug.LogWarning("[GameAudio] Resources/FounderOS/Music/theme is missing: no music");
   Sfx.Instance.GetHashCode();
   GameSettings.Changed += a.ApplyVolumes; a.ApplyVolumes(); return a;
  }
  void OnDestroy() { GameSettings.Changed -= ApplyVolumes; }
  /// <summary>Desktop: F11 switches between borderless fullscreen and a 1600x900 resizable window.</summary>
  void Update() {
   if (Application.isMobilePlatform) return; var kb = UnityEngine.InputSystem.Keyboard.current;
   if (kb == null || !kb.f11Key.wasPressedThisFrame) return;
   SetFullscreen(!Fullscreen);
  }
  /// <summary>Desktop: true when the window is fullscreen (borderless or exclusive).</summary>
  public static bool Fullscreen => Screen.fullScreenMode != FullScreenMode.Windowed;
  public static void SetFullscreen(bool on) {
   if (on) { var r = Screen.currentResolution; Screen.SetResolution(r.width, r.height, FullScreenMode.FullScreenWindow); }
   else Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
  }
  public void ApplyVolumes() {
   if (music != null) { music.volume = GameSettings.Music * .7f; if (GameSettings.Music <= 0) music.Pause(); else if (!music.isPlaying) music.UnPause(); }
   if (sfx != null) foreach (var s in sfx) if (s != null) s.volume = GameSettings.Sound;
  }
 }
}
