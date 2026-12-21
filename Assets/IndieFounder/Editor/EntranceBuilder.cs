using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace IndieFounder.ThreeD.EditorTools {
 /// <summary>v0.20: turns the north-wall door ((Prb)SeparatorDoor) into the studio's front door. It writes one scene root, "Front Entrance",
 /// made of real objects you can select and edit: inside a casing, a daylight transom, and a doormat; outside a casing, a two-step
 /// stoop with a mat, a painted front door, a canopy on brackets, a wall lantern and two flower pots; the step meets the pavement.
 /// The leaf is shut (the pack models it ajar). RoomExpander picks the root up like any prop against the back wall, so it slides with the wall when the room grows.
 /// Materials are saved under Generated/Entrance. Running it again rebuilds the root (your changes to it are lost), so it asks first.</summary>
 public static class EntranceBuilder {
  public const string RootName = "Front Entrance", Dir = "Assets/IndieFounder/Generated/Entrance";

  [MenuItem("Indie Founder 3D/Build Front Entrance")]
  static void Menu() {
   var s = SceneManager.GetActiveScene();
   if (Find(s) != null && !EditorUtility.DisplayDialog("Build Front Entrance", "\"Front Entrance\" will be rebuilt from scratch. Changes you made to it in the scene are lost.", "Rebuild", "Cancel")) return;
   if (Build(s) == null) { EditorUtility.DisplayDialog("Build Front Entrance", "No door found: the scene needs the (Prb)SeparatorDoor on the back wall.", "OK"); return; }
   EditorSceneManager.SaveScene(s); Debug.Log("[Entrance] built into " + s.path);
  }

  public static GameObject Find(Scene s) { foreach (var g in s.GetRootGameObjects()) if (g.name == RootName) return g; return null; }
  public static GameObject Door(Scene s) { foreach (var g in s.GetRootGameObjects()) if (g.name.Contains("SeparatorDoor")) return g; return null; }

  static Bounds Of(GameObject g) { var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }

  static Material Mat(string name, Color c, float smooth = .25f, Color? glow = null) {
   var path = Dir + "/" + name + ".mat";
   var m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")) { name = name };
   m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth);
   if (glow.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow.Value); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
   AssetDatabase.CreateAsset(m, path); return m;
  }

  /// <summary>Rebuilds "Front Entrance" around the door and marks the scene dirty (the caller saves). Null when the scene has no door.</summary>
  public static GameObject Build(Scene scene) {
   var old = Find(scene); if (old != null) Object.DestroyImmediate(old);
   var door = Door(scene); if (door == null) return null;
   if (AssetDatabase.IsValidFolder(Dir)) AssetDatabase.DeleteAsset(Dir);
   AssetDatabase.CreateFolder("Assets/IndieFounder/Generated", "Entrance");

   // the pack models the leaf a little open (about 20°): shut it by giving it the frame's angle (a scene override, the prefab is untouched)
   Transform panel = null, frame = null; foreach (var c in door.GetComponentsInChildren<Transform>()) { if (c.name == "separatorDoor_body") panel = c; if (c.name == "separatorDoor_frame") frame = c; }
   if (panel != null && frame != null) { panel.localRotation = frame.localRotation; PrefabUtility.RecordPrefabInstancePropertyModifications(panel); }
   var db = Of(door);
   // the back wall is lower than the pack's door: scale the door down so it ends under the wall top instead of sticking out above it
   float wallTop = 0; foreach (var g in scene.GetRootGameObjects()) if (g != door) foreach (var r in g.GetComponentsInChildren<Renderer>()) { var b = r.bounds; if (b.min.z > 2.3f && b.max.z < 3.6f && b.size.z < .8f && b.max.y > 1.5f && b.min.y < 1.5f && b.max.x > db.center.x - 1.6f && b.min.x < db.center.x + 1.6f) wallTop = Mathf.Max(wallTop, b.max.y); }
   if (wallTop > 1.8f && db.max.y > wallTop - .12f) { var s = door.transform.localScale; s.y *= (wallTop - .12f) / db.max.y; door.transform.localScale = s; PrefabUtility.RecordPrefabInstancePropertyModifications(door.transform); db = Of(door); }
   float cx = db.center.x, w = db.size.x, top = db.max.y;
   // the wall the door sits in: office pieces on the back wall that cover the door's x
   float wallIn = db.min.z, wallOut = db.max.z;
   // outer face: the house shell the street draws around the studio, or the office wall pieces either side of the opening
   foreach (var g in scene.GetRootGameObjects()) { if (g == door) continue;
    foreach (var r in g.GetComponentsInChildren<Renderer>()) {
     var b = r.bounds; if (b.min.z > 2.3f && b.max.z < 3.6f && b.size.z < .8f && b.max.y > 1.5f && b.min.y < 1.5f && b.max.x > cx - 1.6f && b.min.x < cx + 1.6f) wallOut = Mathf.Max(wallOut, b.max.z);
    } }
   if (wallOut - wallIn < .12f) wallOut = wallIn + .2f;
   Debug.Log("[Entrance] wall top " + wallTop.ToString("0.00") + " door top " + top.ToString("0.00") + " door x " + cx.ToString("0.00") + " wall " + wallIn.ToString("0.00") + ".." + wallOut.ToString("0.00"));

   var trim = Mat("Trim", new Color(.93f, .9f, .84f), .35f);
   var concrete = Mat("Concrete", new Color(.7f, .68f, .64f), .1f);
   
   var matBrown = Mat("Doormat", new Color(.42f, .26f, .17f), .02f);
   var matEdge = Mat("Doormat edge", new Color(.24f, .16f, .11f), .02f);
   var wood = Mat("Canopy wood", new Color(.45f, .29f, .18f), .3f);
   var roof = Mat("Canopy roof", new Color(.24f, .27f, .3f), .35f);
   var iron = Mat("Lantern iron", new Color(.11f, .11f, .12f), .5f);
   var lamp = Mat("Lantern glow", new Color(1f, .86f, .6f), .6f, new Color(1f, .72f, .38f) * 2.2f);
   var sky = Mat("Transom daylight", new Color(.78f, .9f, 1f), .9f, new Color(.62f, .78f, .95f) * .9f);
   var pot = Mat("Terracotta", new Color(.72f, .4f, .26f), .15f);
   var leaf = Mat("Leaves", new Color(.33f, .55f, .27f), .1f);

   var root = new GameObject(RootName); SceneManager.MoveGameObjectToScene(root, scene);
   var inside = new GameObject("Inside").transform; inside.SetParent(root.transform, false);
   var outside = new GameObject("Outside").transform; outside.SetParent(root.transform, false);

   GameObject P(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 size, Material m, Vector3 euler = default) {
    var g = GameObject.CreatePrimitive(type); g.name = name; Object.DestroyImmediate(g.GetComponent<Collider>());
    g.transform.SetParent(parent, false); g.transform.position = pos; g.transform.rotation = Quaternion.Euler(euler); g.transform.localScale = size;
    g.GetComponent<Renderer>().sharedMaterial = m; GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.BatchingStatic); return g;
   }
   GameObject B(Transform parent, string name, Vector3 pos, Vector3 size, Material m, Vector3 euler = default) => P(parent, name, PrimitiveType.Cube, pos, size, m, euler);

   const float T = .09f, D = .035f; // casing width and depth
   float Tr = wallTop > 1.8f ? Mathf.Clamp(wallTop - top - .16f, 0, .3f) : .3f; if (Tr < .12f) Tr = 0; // daylight transom only where the wall leaves room
   float tTop = top + (Tr > 0 ? .04f + Tr : 0);
   void Casing(Transform parent, float z, float dir) {
    B(parent, "Casing left", new Vector3(db.min.x - T * .5f, tTop * .5f, z + dir * D * .5f), new Vector3(T, tTop, D), trim);
    B(parent, "Casing right", new Vector3(db.max.x + T * .5f, tTop * .5f, z + dir * D * .5f), new Vector3(T, tTop, D), trim);
    B(parent, "Casing head", new Vector3(cx, tTop + .06f, z + dir * D * .6f), new Vector3(w + T * 2 + .1f, .12f, D * 1.2f), trim);
    if (Tr <= 0) { B(parent, "Threshold", new Vector3(cx, .012f, z + dir * .03f), new Vector3(w + .06f, .024f, .08f), trim); return; }
    B(parent, "Transom bar", new Vector3(cx, top + .02f, z + dir * D * .5f), new Vector3(w, .05f, D), trim);
    B(parent, "Transom glass", new Vector3(cx, top + .04f + Tr * .5f, z + dir * .004f), new Vector3(w, Tr, .008f), sky);
    for (int i = 1; i < 3; i++) B(parent, "Transom muntin", new Vector3(db.min.x + w * i / 3f, top + .04f + Tr * .5f, z + dir * .012f), new Vector3(.025f, Tr, .02f), trim);
    B(parent, "Threshold", new Vector3(cx, .012f, z + dir * .03f), new Vector3(w + .06f, .024f, .08f), trim);
   }

   // ---- inside
   Casing(inside, wallIn, -1);
   B(inside, "Doormat edge", new Vector3(cx, .006f, wallIn - .36f), new Vector3(w * .95f, .012f, .58f), matEdge);
   B(inside, "Doormat", new Vector3(cx, .008f, wallIn - .36f), new Vector3(w * .95f - .07f, .014f, .51f), matBrown);

   // ---- outside
   Casing(outside, wallOut, 1);
   B(outside, "Stoop", new Vector3(cx, .08f, wallOut + .45f), new Vector3(w + .8f, .16f, .9f), concrete);
   B(outside, "Stoop step", new Vector3(cx, .035f, wallOut + 1.05f), new Vector3(w + .5f, .07f, .32f), concrete);
   B(outside, "Doormat (outside)", new Vector3(cx, .166f, wallOut + .38f), new Vector3(w * .8f, .012f, .42f), matBrown);
   float cy = wallTop > 1.8f ? Mathf.Min(tTop + .22f, wallTop - .04f) : tTop + .22f;
   B(outside, "Canopy", new Vector3(cx, cy, wallOut + .42f), new Vector3(w + .9f, .05f, .88f), roof, new Vector3(12, 0, 0));
   B(outside, "Canopy fascia", new Vector3(cx, cy - .12f, wallOut + .84f), new Vector3(w + .9f, .1f, .04f), wood, new Vector3(12, 0, 0));
   foreach (float s in new[] { -1f, 1f }) {
    float bx = cx + s * (w * .5f + .33f);
    B(outside, "Bracket", new Vector3(bx, cy - .3f, wallOut + .26f), new Vector3(.05f, .05f, .62f), wood, new Vector3(-38, 0, 0));
    // flower pots either side of the stoop
    float px = cx + s * (w * .5f + .58f);
    P(outside, "Flower pot", PrimitiveType.Cylinder, new Vector3(px, .14f, wallOut + .32f), new Vector3(.26f, .14f, .26f), pot);
    P(outside, "Plant", PrimitiveType.Sphere, new Vector3(px, .38f, wallOut + .32f), new Vector3(.34f, .3f, .34f), leaf);
   }
   float lx = db.max.x + .32f;
   B(outside, "Lantern plate", new Vector3(lx, 1.62f, wallOut + .012f), new Vector3(.12f, .22f, .025f), iron);
   B(outside, "Lantern arm", new Vector3(lx, 1.66f, wallOut + .07f), new Vector3(.025f, .025f, .1f), iron);
   B(outside, "Lantern glass", new Vector3(lx, 1.58f, wallOut + .14f), new Vector3(.11f, .17f, .11f), lamp);
   B(outside, "Lantern cap", new Vector3(lx, 1.68f, wallOut + .14f), new Vector3(.15f, .03f, .15f), iron);
   // the door as seen from the street: a painted panel door with two raised panels, a brass knob and a house number
   var paint = Mat("Front door paint", new Color(.16f, .36f, .4f), .45f); var brass = Mat("Brass", new Color(.85f, .66f, .3f), .8f);
   float dw = w - .02f, dh = top - .03f;
   B(outside, "Front door", new Vector3(cx, dh * .5f + .02f, wallOut + .012f), new Vector3(dw, dh, .024f), paint);
   B(outside, "Door panel top", new Vector3(cx, dh * .72f, wallOut + .028f), new Vector3(dw * .7f, dh * .3f, .012f), paint);
   B(outside, "Door panel bottom", new Vector3(cx, dh * .3f, wallOut + .028f), new Vector3(dw * .7f, dh * .34f, .012f), paint);
   P(outside, "Door knob", PrimitiveType.Sphere, new Vector3(db.min.x + .12f, 1.0f, wallOut + .055f), new Vector3(.065f, .065f, .065f), brass);
   B(outside, "Letter slot", new Vector3(cx, dh * .53f, wallOut + .03f), new Vector3(dw * .32f, .035f, .012f), brass);
   B(outside, "House number", new Vector3(db.min.x - .3f, 1.75f, wallOut + .012f), new Vector3(.16f, .2f, .02f), brass);

   AssetDatabase.SaveAssets(); EditorSceneManager.MarkSceneDirty(scene); return root;
  }
 }
}
