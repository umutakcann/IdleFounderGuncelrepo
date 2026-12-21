using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace IndieFounder.ThreeD.EditorTests {
 public class S20NeighborhoodTests {
  static readonly Vector3 View = new Vector3(-1, 0, 1).normalized; // default camera: looks toward -x, +z
  static bool Hides(float x, float z, float height) => Neighborhood.Covers(new Bounds(new Vector3(x, height / 2, z), new Vector3(2, height, 2)), View, Vector3.zero, 3, 3);
  [Test] public void TallThingBetweenCameraAndRoomIsHidden() => Assert.IsTrue(Hides(4.5f, -4.5f, 4));
  [Test] public void ThingsBehindTheRoomStay() { Assert.IsFalse(Hides(-6, 6, 4)); Assert.IsFalse(Hides(0, 8, 4)); }
  [Test] public void FarThingsOnTheCameraSideStay() => Assert.IsFalse(Hides(9, -9, 3));

  [Test] public void PiecesFollowTheGrowingRoom() {
   Assert.AreEqual(2f, NeighborhoodPiece.Shift(new Vector2(1, 1), 2), 1e-4f, "moves with the wall");
   Assert.AreEqual(1f, NeighborhoodPiece.Shift(new Vector2(0, 1), 2), 1e-4f, "a stretching piece's centre moves half");
   Assert.AreEqual(0f, NeighborhoodPiece.Shift(Vector2.zero, 3), 1e-4f);
   Assert.AreEqual(1.5f, NeighborhoodPiece.Stretch(new Vector2(0, 1), 3, 6), 1e-4f, "6 m long + 3 m");
   Assert.AreEqual(1f, NeighborhoodPiece.Stretch(new Vector2(1, 1), 3, 6), 1e-4f, "equal weights never stretch");
  }

  /// <summary>S05 holds the street and the left wall as real objects whose meshes and materials are saved assets (nothing built on Play).</summary>
  [Test] public void SceneHoldsTheBakedStreet() {
   var path = "Assets/IndieFounder/Scenes/S05.unity"; var open = EditorSceneManager.GetActiveScene().path == path;
   var s = open ? EditorSceneManager.GetActiveScene() : EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
   try {
    var root = Neighborhood.Find(s); Assert.IsNotNull(root, "Neighbourhood root in S05");
    var pieces = root.GetComponentsInChildren<NeighborhoodPiece>(true); Assert.Greater(pieces.Length, 100);
    Assert.IsTrue(pieces.Any(p => p.drive != 0), "driving cars"); Assert.IsTrue(pieces.Any(p => p.hideInFront), "tall pieces");
    foreach (var f in root.GetComponentsInChildren<MeshFilter>(true)) { Assert.IsNotNull(f.sharedMesh, f.name); Assert.IsTrue(AssetDatabase.Contains(f.sharedMesh), f.name + " mesh is an asset"); }
    foreach (var r in root.GetComponentsInChildren<Renderer>(true)) foreach (var m in r.sharedMaterials) { Assert.IsNotNull(m, r.name); Assert.IsTrue(AssetDatabase.Contains(m), r.name + " material is an asset"); }
    var wall = s.GetRootGameObjects().Select(g => g.GetComponent<WestWall>()).FirstOrDefault(w => w != null); Assert.IsNotNull(wall, "West wall in S05");
    foreach (var r in wall.GetComponentsInChildren<Renderer>(true)) Assert.IsTrue(AssetDatabase.Contains(r.sharedMaterial), r.name + " material is an asset");
    Assert.AreEqual(3, wall.transform.Cast<Transform>().Count(t => t.name.StartsWith("Poster ")));
   } finally { if (!open) EditorSceneManager.CloseScene(s, true); }
  }
 }
}
