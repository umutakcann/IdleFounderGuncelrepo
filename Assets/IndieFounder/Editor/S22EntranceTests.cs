using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using IndieFounder.ThreeD.EditorTools;
namespace IndieFounder.ThreeD.EditorTests {
 /// <summary>v0.20 front door: S05 holds "Front Entrance" (real objects, saved materials), the door leaf is shut and the door ends under the wall top.</summary>
 public class S22EntranceTests {
  [Test] public void SceneHasAClosedFrontDoorThatLeadsOutside() {
   var path = "Assets/IndieFounder/Scenes/S05.unity"; var open = EditorSceneManager.GetActiveScene().path == path;
   var s = open ? EditorSceneManager.GetActiveScene() : EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
   try {
    var root = EntranceBuilder.Find(s); Assert.IsNotNull(root, "Front Entrance in S05");
    var names = root.GetComponentsInChildren<Transform>(true).Select(t => t.name).ToList();
    foreach (var n in new[] { "Front door", "Stoop", "Canopy", "Lantern glass", "Doormat", "Casing left" }) Assert.Contains(n, names);
    Assert.IsNull(root.GetComponentInChildren<Light>(true), "no Light: RoomExpander skips roots with lights, the door must slide with the wall");
    foreach (var r in root.GetComponentsInChildren<Renderer>(true)) Assert.IsTrue(AssetDatabase.Contains(r.sharedMaterial), r.name + " material is an asset");
    var door = EntranceBuilder.Door(s); Assert.IsNotNull(door);
    var leaf = door.GetComponentsInChildren<Transform>().First(t => t.name == "separatorDoor_body");
    var frame = door.GetComponentsInChildren<Transform>().First(t => t.name == "separatorDoor_frame");
    Assert.Less(Quaternion.Angle(leaf.localRotation, frame.localRotation), .5f, "door leaf is shut");
    var outside = root.transform.Find("Outside/Front door").GetComponent<Renderer>().bounds;
    var stoop = root.transform.Find("Outside/Stoop").GetComponent<Renderer>().bounds;
    Assert.Greater(stoop.center.z, outside.center.z, "the stoop is on the street side of the door");
    var top = door.GetComponentsInChildren<Renderer>().Select(r => r.bounds.max.y).Max();
    Assert.Less(top, 2.32f, "door ends under the back wall top");
   } finally { if (!open) EditorSceneManager.CloseScene(s, true); }
  }
 }
}