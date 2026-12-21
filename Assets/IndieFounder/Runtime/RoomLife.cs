using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S08 "life" layer for the office: screen glow on the founder while coding, sunlight that drifts through the day,
 /// dust in the light, confetti for big moments. Works with any hand-made scene (finds lights/monitors by name), adds no furniture.</summary>
 public class RoomLife : MonoBehaviour {
  Foundation host; Light sun, screen; Transform monitor; ParticleSystem dust, confetti; Quaternion sunBase; Color sunColor = Color.white; float sunIntensity = 1, flicker;
  public const float DayLength = 480f; // seconds of real time for one light cycle (morning → golden hour)
  static Material spriteMat;

  public void Init(Foundation f) {
   host = f;
   foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { sun = l; break; }
   if (sun != null) { sunBase = sun.transform.rotation; sunColor = sun.color; sunIntensity = sun.intensity; }
   monitor = FindMonitor();
   if (monitor != null) {
    var go = new GameObject("Screen Glow (runtime)"); screen = go.AddComponent<Light>(); screen.type = LightType.Point; screen.range = 1.8f; screen.color = new Color(.55f, .75f, 1f); screen.intensity = 0; screen.shadows = LightShadows.None;
   }
   spriteMat = new Material(Shader.Find("Sprites/Default"));
   // S14: no particles (dust specks and confetti read as noise on screen); the methods stay for a later, calmer effect
  }

  /// <summary>Low profile turns off the dust particles and the screen glow light.</summary>
  public void SetDetail(bool high) { if (dust != null) dust.gameObject.SetActive(high); if (screen != null) screen.enabled = high; }

  static Transform FindMonitor() {
   Transform best = null; float bestArea = 0;
   foreach (var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None)) {
    var n = r.name.ToLowerInvariant(); if (!(n.Contains("monitor") || n.Contains("screen") || n.Contains("display"))) continue; if (n.Contains("stand") || n.Contains("preview")) continue;
    var b = r.bounds; float area = b.size.x * b.size.y + b.size.z * b.size.y; if (area > bestArea) { bestArea = area; best = r.transform; }
   }
   return best;
  }
  static Bounds BoundsOf(Transform t) { var rs = t.GetComponentsInChildren<Renderer>(); var b = rs.Length > 0 ? rs[0].bounds : new Bounds(t.position, Vector3.zero); foreach (var r in rs) b.Encapsulate(r.bounds); return b; }

  void Update() {
   var g = host != null ? host.Game : null; float dt = Time.unscaledDeltaTime;
   // screen glow: lights the founder's face while they code
   if (screen != null && monitor != null) {
    var mb = BoundsOf(monitor); var face = host.MainCharacter != null ? BoundsOf(host.MainCharacter).center : mb.center + Vector3.back;
    var dir = face - mb.center; dir.y = 0; screen.transform.position = mb.center + (dir.sqrMagnitude > .001f ? dir.normalized * .35f : Vector3.zero);
    bool coding = g != null && g.Developing && !host.Paused; flicker += dt * (coding ? 9 : 2);
    Sfx.Instance.Typing(coding && !host.InTitle && host.FounderStatus == "Working"); // S17 keyboard clicks while the founder codes
    float target = coding ? 1.6f + Mathf.PerlinNoise(flicker, .3f) * .7f : .35f;
    screen.intensity = Mathf.Lerp(screen.intensity, target, dt * 4);
   }
   // sunlight: a slow, always-readable day (morning → noon → golden hour → morning), never dark
   if (sun != null && !host.InTitle) {
    float ph = Mathf.Repeat(Time.time / DayLength, 1);
    float elev = Mathf.Lerp(-14, 14, Mathf.Sin(ph * Mathf.PI * 2) * .5f + .5f);
    sun.transform.rotation = Quaternion.AngleAxis(elev, sunBase * Vector3.right) * sunBase * Quaternion.Euler(0, Mathf.Sin(ph * Mathf.PI * 2) * 12, 0);
    var golden = new Color(1f, .78f, .58f); float warm = Mathf.Clamp01(Mathf.Cos(ph * Mathf.PI * 2) * -.5f + .5f) * .55f;
    sun.color = Color.Lerp(sunColor, golden, warm); sun.intensity = sunIntensity * (1 - warm * .15f);
   }
  }

  /// <summary>Confetti burst above the founder (published a game, finished a goal).</summary>
  public void Celebrate() {
   if (confetti == null) return; var at = host.MainCharacter != null ? BoundsOf(host.MainCharacter).center + Vector3.up * .6f : new Vector3(0, 1.5f, 0);
   confetti.transform.position = at; confetti.Emit(70);
  }

  ParticleSystem MakeDust() {
   var go = new GameObject("Dust (runtime)"); go.transform.position = new Vector3(0, 1.3f, 0);
   var ps = go.AddComponent<ParticleSystem>(); ps.Stop();
   var m = ps.main; m.loop = true; m.startLifetime = 12; m.startSpeed = .02f; m.startSize = new ParticleSystem.MinMaxCurve(.012f, .03f); m.startColor = new Color(1, .97f, .9f, .35f); m.maxParticles = 120; m.simulationSpace = ParticleSystemSimulationSpace.World; m.prewarm = true;
   var e = ps.emission; e.rateOverTime = 7;
   var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(5, 1.8f, 5);
   var n = ps.noise; n.enabled = true; n.strength = .04f; n.frequency = .2f;
   var col = ps.colorOverLifetime; col.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(1, .8f), new GradientAlphaKey(0, 1) }); col.color = gr;
   var r = go.GetComponent<ParticleSystemRenderer>(); r.material = spriteMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
   ps.Play(); return ps;
  }
  ParticleSystem MakeConfetti() {
   var go = new GameObject("Confetti (runtime)");
   var ps = go.AddComponent<ParticleSystem>(); ps.Stop();
   var m = ps.main; m.loop = false; m.playOnAwake = false; m.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.4f); m.startSpeed = new ParticleSystem.MinMaxCurve(2f, 3.6f); m.startSize = new ParticleSystem.MinMaxCurve(.04f, .07f); m.gravityModifier = .7f; m.maxParticles = 300; m.simulationSpace = ParticleSystemSimulationSpace.World;
   m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, .82f, .3f), new Color(.55f, .45f, 1f)); m.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
   var e = ps.emission; e.enabled = false;
   var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 35; sh.radius = .05f; go.transform.rotation = Quaternion.Euler(-90, 0, 0);
   var r = go.GetComponent<ParticleSystemRenderer>(); r.material = spriteMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
   return ps;
  }
 }
}
