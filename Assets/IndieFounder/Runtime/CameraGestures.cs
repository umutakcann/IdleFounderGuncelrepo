using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S09 camera controls. Touch: one-finger drag = orbit, pinch = zoom, double-tap = reset view.
 /// Mouse: left-drag on empty space (after a few px), right- or middle-drag = orbit, wheel = zoom. Gestures that start on UI are ignored. A drag only starts after a few pixels,
 /// so taps keep working (character lines, furniture select).</summary>
 public static class CameraGestures {
  public const float MinZoom = 3.5f, MaxZoom = 9f;
  const float DragStartPx = 10f, OrbitDegPerPx = .32f, KeyDegPerSec = 110f;
  static bool dragging, started, overUI; static Vector2 startPos, lastPos; static float lastPinch = -1, lastTapTime = -1; static Vector2 lastTapPos;
  public static bool Dragging => dragging; public static bool KeyTurning { get; private set; }
  /// <param name="isOverUI">Returns true when a screen point is over the Founder OS UI.</param>
  public static void Step(ref float yaw, ref float zoom, float defaultYaw, float defaultZoom, System.Func<Vector2, bool> isOverUI) {
#if ENABLE_INPUT_SYSTEM
   var ts = UnityEngine.InputSystem.Touchscreen.current;
   int touches = 0; Vector2 p0 = default, p1 = default;
   if (ts != null) foreach (var t in ts.touches) { if (!t.press.isPressed) continue; if (touches == 0) p0 = t.position.ReadValue(); else if (touches == 1) p1 = t.position.ReadValue(); touches++; }
   if (touches >= 2) {
    float d = Vector2.Distance(p0, p1);
    if (lastPinch > 0 && !overUI) zoom = Mathf.Clamp(zoom * lastPinch / Mathf.Max(d, 1f), MinZoom, MaxZoom);
    if (lastPinch < 0) overUI = isOverUI(p0) || isOverUI(p1);
    lastPinch = d; dragging = false; started = false; return;
   }
   lastPinch = -1;
   if (touches == 1) { Orbit(ref yaw, p0, true, isOverUI); return; }
   if (ts != null && started) { // finger lifted: double-tap reset
    if (!dragging && !overUI) { if (Time.unscaledTime - lastTapTime < .3f && Vector2.Distance(startPos, lastTapPos) < 40) { yaw = defaultYaw; zoom = defaultZoom; lastTapTime = -1; } else { lastTapTime = Time.unscaledTime; lastTapPos = startPos; } }
    started = false; dragging = false; return;
   }
   var kb = UnityEngine.InputSystem.Keyboard.current; // desktop: Q / E (or , / .) turn the room
   if (kb != null) { float k = (kb.qKey.isPressed || kb.commaKey.isPressed ? 1 : 0) - (kb.eKey.isPressed || kb.periodKey.isPressed ? 1 : 0); if (k != 0) { yaw += k * KeyDegPerSec * Mathf.Min(Time.unscaledDeltaTime, .1f); KeyTurning = true; } else KeyTurning = false; }
   var m = UnityEngine.InputSystem.Mouse.current;
   if (m != null) {
    var mp = m.position.ReadValue();
    float wheel = m.scroll.ReadValue().y;
    if (Mathf.Abs(wheel) > .01f && !isOverUI(mp)) { float notches = Mathf.Abs(wheel) >= 60 ? wheel / 120f : wheel; zoom = Mathf.Clamp(zoom * Mathf.Pow(.9f, notches), MinZoom, MaxZoom); }
    bool held = m.rightButton.isPressed || m.middleButton.isPressed, left = m.leftButton.isPressed;
    if (held) Orbit(ref yaw, mp, false, isOverUI); else if (left) Orbit(ref yaw, mp, true, isOverUI); else { started = false; dragging = false; }
   }
#endif
  }
  static void Orbit(ref float yaw, Vector2 p, bool touch, System.Func<Vector2, bool> isOverUI) {
   if (!started) { started = true; dragging = false; startPos = lastPos = p; overUI = isOverUI(p); return; }
   if (overUI) return;
   if (!dragging && Vector2.Distance(p, startPos) > (touch ? DragStartPx : 2f)) dragging = true;
   if (dragging) { yaw += (p.x - lastPos.x) * OrbitDegPerPx; if (yaw > 180) yaw -= 360; if (yaw < -180) yaw += 360; }
   lastPos = p;
  }
 }
}
