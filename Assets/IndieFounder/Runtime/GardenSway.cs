using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>A light breeze for the garden behind the window: each plant leans a little, out of step with its neighbours.
 /// Taller plants sway slower and wider. Cheap: one rotation per plant per frame.</summary>
 public class GardenSway : MonoBehaviour {
  Transform[] plants; Quaternion[] rest; float[] phase, speed, amp;
  void Start() {
   var root = transform.Find("Plants"); if (root == null) { enabled = false; return; }
   int n = root.childCount; plants = new Transform[n]; rest = new Quaternion[n]; phase = new float[n]; speed = new float[n]; amp = new float[n];
   for (int i = 0; i < n; i++) {
    var t = root.GetChild(i); plants[i] = t; rest[i] = t.localRotation; float h = t.localScale.y;
    phase[i] = t.position.x * 1.7f + t.position.z * 2.3f; speed[i] = Mathf.Lerp(1.6f, .7f, Mathf.InverseLerp(.2f, 2.8f, h)); amp[i] = Mathf.Lerp(4f, 1.6f, Mathf.InverseLerp(.2f, 2.8f, h));
   }
  }
  void Update() {
   float t = Time.time;
   float gust = .75f + .25f * Mathf.Sin(t * .23f) * Mathf.Sin(t * .61f + 1.3f);
   for (int i = 0; i < plants.Length; i++) {
    float a = Mathf.Sin(t * speed[i] + phase[i]) * amp[i] * gust;
    plants[i].localRotation = rest[i] * Quaternion.Euler(a, 0, a * .6f);
   }
  }
 }
}
