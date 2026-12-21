using System;

using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S17 sound kit, synthesized at start-up so the build needs no audio files:
 /// mechanical keyboard clicks while the founder codes, soft UI clicks / hover ticks, a coin and a success chime.
 /// Music is the soundtrack file Resources/FounderOS/Music/theme (see GameAudio).</summary>
 public class Sfx : MonoBehaviour {
  const int SR = 22050;
  static Sfx inst; AudioSource ui, keys; AudioClip[] keyClips, spaceClips; AudioClip click, hover, chime;
  public static Sfx Instance { get { if (inst == null) { var go = new GameObject("Sfx"); DontDestroyOnLoad(go); inst = go.AddComponent<Sfx>(); } return inst; } }
  void Awake() {
   inst = this;
   ui = gameObject.AddComponent<AudioSource>(); ui.playOnAwake = false;
   keys = gameObject.AddComponent<AudioSource>(); keys.playOnAwake = false;
   var r = new System.Random(7);
   keyClips = new AudioClip[8]; for (int i = 0; i < keyClips.Length; i++) keyClips[i] = Clip("key" + i, Key(r, false));
   spaceClips = new AudioClip[2]; for (int i = 0; i < spaceClips.Length; i++) spaceClips[i] = Clip("space" + i, Key(r, true));
   click = Clip("click", SynthClick()); hover = Clip("hover", SynthHover()); chime = Clip("chime", Chime()); coin = Clip("coin", CoinTone());
  }
  static AudioClip Clip(string name, float[] d) { var c = AudioClip.Create(name, d.Length, 1, SR, false); c.SetData(d, 0); return c; }
  static float Vol => GameSettings.Sound;

  public static void Click() { var s = Instance; s.ui.PlayOneShot(s.click, .55f * Vol); }
  public static void Hover() { var s = Instance; s.ui.PlayOneShot(s.hover, .18f * Vol); }
  /// <summary>S19: purchase / sale — two quick bright notes (B5 → E6).</summary>
  public static void Coin() { var s = Instance; s.ui.PlayOneShot(s.coin, .42f * Vol); }
  AudioClip coin;
  static float[] CoinTone() { int n = (int)(SR * .26f); var d = new float[n]; for (int i = 0; i < n; i++) { float t = i / (float)SR; float f = t < .07f ? 987.8f : 1318.5f; float env = t < .07f ? 1 - t / .09f : Mathf.Exp(-(t - .07f) * 14); d[i] = (Mathf.Sin(2 * Mathf.PI * f * t) * .7f + Mathf.Sin(4 * Mathf.PI * f * t) * .15f) * env * .6f; } return d; }
  public static void Success() { var s = Instance; s.ui.PlayOneShot(s.chime, .5f * Vol); }

  // ---- typing: bursts of 3–9 keys, a space now and then, short thinking pauses
  float nextKey; int burst;
  /// <summary>Call every frame with whether the founder is at the desk coding.</summary>
  public void Typing(bool on) {
   if (!on) { burst = 0; return; }
   if (Time.unscaledTime < nextKey) return;
   if (burst <= 0) { burst = UnityEngine.Random.Range(3, 10); nextKey = Time.unscaledTime + UnityEngine.Random.Range(.25f, 1.1f); return; }
   burst--; bool space = burst == 0 && UnityEngine.Random.value < .45f;
   var c = space ? spaceClips[UnityEngine.Random.Range(0, spaceClips.Length)] : keyClips[UnityEngine.Random.Range(0, keyClips.Length)];
   keys.pitch = UnityEngine.Random.Range(.94f, 1.07f); keys.PlayOneShot(c, UnityEngine.Random.Range(.16f, .26f) * Vol);
   nextKey = Time.unscaledTime + UnityEngine.Random.Range(.06f, .15f);
  }

  // ---- one-shot synthesis
  static float[] Key(System.Random r, bool space) {
   int n = (int)(SR * (space ? .11f : .075f)); var d = new float[n];
   float body = space ? 150 + (float)r.NextDouble() * 30 : 260 + (float)r.NextDouble() * 160, lp = 0, hpPrev = 0;
   float rel = space ? .045f : .028f + (float)r.NextDouble() * .012f; // key bottoming out, then the release click
   for (int i = 0; i < n; i++) {
    float t = i / (float)SR, noise = (float)(r.NextDouble() * 2 - 1);
    float hp = noise - hpPrev; hpPrev = noise; // bright tick
    lp += (noise - lp) * .25f;                  // plastic "thock"
    float s = hp * .55f * Mathf.Exp(-t * 900) + lp * 1.4f * Mathf.Exp(-t * 120) + Mathf.Sin(2 * Mathf.PI * body * t) * .45f * Mathf.Exp(-t * 90);
    if (t > rel) { float u = t - rel; s += hp * .2f * Mathf.Exp(-u * 1400) + Mathf.Sin(2 * Mathf.PI * body * 1.6f * u) * .12f * Mathf.Exp(-u * 160); }
    d[i] = s * .8f;
   }
   return d;
  }
  static float[] SynthClick() {
   int n = (int)(SR * .06f); var d = new float[n]; var r = new System.Random(3);
   for (int i = 0; i < n; i++) { float t = i / (float)SR, f = Mathf.Lerp(1100, 620, Mathf.Clamp01(t / .03f)); d[i] = (Mathf.Sin(2 * Mathf.PI * f * t) * .7f + (float)(r.NextDouble() * 2 - 1) * .08f * Mathf.Exp(-t * 600)) * Mathf.Exp(-t * 70) * Mathf.Clamp01(t * 3000); }
   return d;
  }
  static float[] SynthHover() {
   int n = (int)(SR * .025f); var d = new float[n];
   for (int i = 0; i < n; i++) { float t = i / (float)SR; d[i] = Mathf.Sin(2 * Mathf.PI * 1500 * t) * Mathf.Exp(-t * 220) * Mathf.Clamp01(t * 4000) * .6f; }
   return d;
  }
  static float[] Chime() {
   int n = (int)(SR * 1.1f); var d = new float[n]; float[] f = { 783.99f, 987.77f, 1174.66f, 1567.98f }; // G5 B5 D6 G6
   for (int k = 0; k < f.Length; k++) { int o = (int)(SR * .075f * k); for (int i = o; i < n; i++) { float t = (i - o) / (float)SR; d[i] += (Mathf.Sin(2 * Mathf.PI * f[k] * t) + .25f * Mathf.Sin(2 * Mathf.PI * f[k] * 2.01f * t) * Mathf.Exp(-t * 6)) * Mathf.Exp(-t * 3.2f) * Mathf.Clamp01(t * 400) * .22f; } }
   return d;
  }

 }
}
