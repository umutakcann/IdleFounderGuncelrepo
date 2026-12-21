using UnityEngine;
namespace IndieFounder.ThreeD {
 /// <summary>S20: one object of the street outside the studio (a house, a tree, the road, a car...). It is a normal scene object: move, rotate,
 /// scale, copy or delete it in the editor. When the room grows, each edge of the piece follows the moved wall by its weight
 /// (0 = stays where you put it, 1 = moves the full metre with the wall, 0.5 = half): equal weights move it, different weights stretch it.</summary>
 [DisallowMultipleComponent]
 public class NeighborhoodPiece : MonoBehaviour {
  [Tooltip("West and east edge: how much they follow the room when it grows east (+x). 0 = stays, 1 = moves with the right wall.")]
  public Vector2 followX;
  [Tooltip("South and north edge: how much they follow the room when it grows north (+z, the window wall). 0 = stays, 1 = moves with it.")]
  public Vector2 followZ;
  [Tooltip("Keep only its shadow while it stands between the camera and the room, so it never blocks the view.")]
  public bool hideInFront;
  [Tooltip("Drives along the street at this speed in m/s (negative = the other way). 0 = parked.")]
  public float drive;

  Vector3 pos, scale, size; bool captured;

  /// <summary>Remembers the pose set in the scene; growth is always applied on top of it.</summary>
  public void Capture() {
   pos = transform.localPosition; scale = transform.localScale; captured = true; size = Vector3.zero;
   var rs = GetComponentsInChildren<Renderer>(true); if (rs.Length == 0) return; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); size = b.size;
  }
  public void Apply(int ex, int ez) {
   if (!captured) Capture();
   transform.localPosition = pos + new Vector3(Shift(followX, ex), 0, Shift(followZ, ez));
   transform.localScale = new Vector3(scale.x * Stretch(followX, ex, size.x), scale.y, scale.z * Stretch(followZ, ez, size.z));
  }
  /// <summary>Movement of the piece's centre when the room grows by <paramref name="grow"/> metres.</summary>
  public static float Shift(Vector2 follow, int grow) => grow * (follow.x + follow.y) * .5f;
  /// <summary>Scale factor along one axis: the piece gets longer by grow × (far weight − near weight) metres.</summary>
  public static float Stretch(Vector2 follow, int grow, float length) => length < .01f || Mathf.Approximately(follow.x, follow.y) ? 1 : Mathf.Max(.05f, (length + grow * (follow.y - follow.x)) / length);
 }
}
