// Garden behind the window wall (north, z = 3). Built from the user's "Grass And Flowers Pack 1" sprites and "Outdoor Ground Textures".
// Menu: Indie Founder 3D/Build Garden. Re-running it replaces the old garden; the layout is deterministic (fixed seed).
// The camera is orthographic, pitch ~37°, yaw 0–90°, so the window shows a strip ~1–3 m behind the wall, and the back hedge
// and tree crowns peek over the wall top. At yaw 90 the garden is seen from the side, so it is a tidy diorama plot.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IndieFounder.EditorTools {
 public static class GardenBuilder {
  const string Pack = "Assets/Grass And Flowers Pack 1/", Ground = "Assets/ADG_Textures/ground_vol1/", Out = "Assets/IndieFounder/Garden/";
  const float X0 = -3.6f, X1 = 5.6f, Z0 = 3.07f, Z1 = 7.2f, Bed = 3.85f, Top = -0.01f;
  static System.Random rng;
  static float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

  [MenuItem("Indie Founder 3D/Build Garden (window view)")]
  public static void Build() {
   rng = new System.Random(20261206);
   Directory.CreateDirectory(Out + "Materials");
   var old = GameObject.Find("Garden"); if (old != null) Object.DestroyImmediate(old);
   var root = new GameObject("Garden"); root.isStatic = false;
   var cross = CrossMesh();

   // --- ground: a slab like the room's foundation, lawn + a leafy soil bed under the window, a stone edge between them
   // the window "portal": the garden is drawn only inside this opening (see GardenPortalMask / GardenPortalLit)
   var mask = AssetDatabase.LoadAssetAtPath<Material>(Out + "Materials/Garden_PortalMask.mat"); if (mask == null) { mask = new Material(Shader.Find("IndieFounder/GardenPortalMask")); AssetDatabase.CreateAsset(mask, Out + "Materials/Garden_PortalMask.mat"); }
   var portal = GameObject.CreatePrimitive(PrimitiveType.Quad); portal.name = "Window portal"; Object.DestroyImmediate(portal.GetComponent<Collider>()); portal.transform.SetParent(root.transform, false);
   portal.transform.localPosition = new Vector3(0, 1.64f, 3.0f); portal.transform.localScale = new Vector3(2.42f, 1.36f, 1); var pr = portal.GetComponent<MeshRenderer>(); pr.sharedMaterial = mask; pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; pr.receiveShadows = false;
   var lawn = Lit("Garden_Lawn", Ground + "ground6/ground6_Diffuse.tga", Ground + "ground6/ground6_Normal.tga", new Color(.86f, .95f, .84f), 3.2f);
   var bed = Lit("Garden_LeafSoil", Ground + "ground14/ground14_Diffuse.tga", Ground + "ground14/ground14_Normal.tga", Color.white, 3f);
   Plane(root, "Lawn", X0, Bed, X1, Z1, lawn);
   Plane(root, "Flower bed", X0, Z0, X1, Bed, bed);
   var stone = Lit("Garden_Stone", null, null, new Color(.78f, .76f, .72f), 1);
   for (float x = X0 + .02f; x < X1 - .1f; x += .36f) { var s = Box(root, "Edge stone", x + .17f, Top + .035f, Bed, .32f, .07f + R(-.01f, .015f), .1f, stone); s.transform.Rotate(0, R(-3, 3), 0); }

   // --- plants (texture, height range)
   var bedTall = new[] { ("Flower/Flower 9", 1.1f, 1.35f), ("Flower/Flower 10", 1.05f, 1.3f), ("Flower/Flower 24", .85f, 1.05f), ("Flower/Flower 25", .85f, 1.05f), ("Flower/Flower 19", .9f, 1.1f),
    ("Flower/Flower 30", 1.0f, 1.25f), ("Flower/Flower 28", .8f, 1.0f), ("Flower/Flower 31", 1.0f, 1.2f), ("Flower/Flower 3", .85f, 1.0f), ("Flower/Flower 15", .85f, 1.0f) };
   var bandMid = new[] { ("Flower/Flower 24", .5f, .75f), ("Flower/Flower 25", .5f, .75f), ("Flower/Flower 28", .45f, .65f), ("Flower/Flower 29", .45f, .65f), ("Flower/Flower 3", .5f, .7f),
    ("Flower/Flower 19", .5f, .7f), ("Flower/Flower 9", .7f, .9f), ("Flower/Flower 22", .45f, .6f), ("Flower/Flower 4", .5f, .7f) };
   var lawnSmall = new[] { ("Flower/Grass Flower 1", .22f, .32f), ("Flower/Grass Flower 3", .22f, .3f), ("Flower/Grass Flower 4", .2f, .3f), ("Flower/Grass Flower 6", .22f, .32f), ("Flower/Grass Flower 7", .2f, .28f),
    ("Flower/Grass Flower 8", .22f, .3f), ("Flower/Grass Flower 10", .2f, .3f), ("Grass/Grass 3", .25f, .35f) };
   var tufts = new[] { ("Grass/Grass 1", .45f, .6f), ("Grass/Grass 2", .4f, .55f) };
   var hedge = new[] { ("Bush/Bush 5", 1.0f, 1.25f), ("Bush/Bush 6", 1.0f, 1.25f) };

   var plants = new GameObject("Plants"); plants.transform.SetParent(root.transform, false);
   // flower bed: two staggered rows, tall at the back (near the wall) so the window shows the flower heads
   int i = 0; for (float x = X0 + .2f; x < X1 - .15f; x += R(.26f, .36f), i++) { var p = bedTall[rng.Next(bedTall.Length)]; Plant(plants, cross, p, x, (i % 2 == 0) ? R(3.28f, 3.42f) : R(3.55f, 3.7f)); }
   // lawn: small flowers and tufts, denser near the bed, a clear patch in the middle to read as a lawn
   for (int k = 0; k < 70; k++) { float x = R(X0 + .15f, X1 - .15f), z = Mathf.Lerp(Bed + .12f, Z1 - .5f, Mathf.Pow((float)rng.NextDouble(), 1.6f)); if (Mathf.Abs(x - .4f) < .9f && z > 4.4f && z < 5.4f && rng.NextDouble() < .75) continue; Plant(plants, cross, lawnSmall[rng.Next(lawnSmall.Length)], x, z); }
   for (int k = 0; k < 14; k++) Plant(plants, cross, tufts[rng.Next(tufts.Length)], R(X0 + .2f, X1 - .2f), R(Bed + .2f, Z1 - .6f));
   // the band the window actually shows (about 1–2.5 m behind the wall): flower clusters, so the view is never just lawn
   for (int c = 0; c < 6; c++) { float cx = R(-.8f, 3.4f), cz = R(4.15f, 5.5f); var kind = bandMid[rng.Next(bandMid.Length)]; int n = rng.Next(3, 6); for (int k = 0; k < n; k++) Plant(plants, cross, rng.NextDouble() < .7 ? kind : bandMid[rng.Next(bandMid.Length)], cx + R(-.35f, .35f), cz + R(-.25f, .25f)); }
   // back hedge along the far edge: this is what shows above the wall top, so it must be full
   for (float x = X0 + .35f; x < X1 - .2f; x += R(.5f, .62f)) Plant(plants, cross, hedge[rng.Next(hedge.Length)], x, R(6.15f, 6.35f));
   // right end: bushes fill the window's right side (rays through the window drift towards +x)
   Plant(plants, cross, ("Bush/Bush 6", 1.2f, 1.35f), 2.65f, 4.75f); Plant(plants, cross, ("Bush/Bush 5", 1.15f, 1.3f), 2.75f, 5.45f); Plant(plants, cross, ("Grass/Grass 1", .6f, .7f), 2.3f, 4.25f);
   // trees: two green ones and a red maple as the accent the eye goes to
   Plant(plants, cross, ("Small Tree/Small Tree 2", 2.6f, 2.6f), -2.1f, 5.7f);
   Plant(plants, cross, ("Small Tree/Small Tree 5", 2.7f, 2.7f), 3.4f, 5.9f); Plant(plants, cross, ("Small Tree/Small Tree 2", 2.5f, 2.5f), 4.8f, 6.3f);
   Plant(plants, cross, ("Bush/Bush 6", 1.1f, 1.2f), 4.2f, 5.0f); Plant(plants, cross, ("Flower/Flower 9", .9f, 1.0f), 3.6f, 4.4f);
   Plant(plants, cross, ("Small Tree/Small Tree 8", 2.4f, 2.4f), 1.05f, 5.45f);
   Plant(plants, cross, ("Small Tree/Small Tree 1", 2.8f, 2.8f), -.35f, 5.75f); Plant(plants, cross, ("Small Tree/Small Tree 1", 2.6f, 2.6f), 2.3f, 6.0f);
   Plant(plants, cross, ("Bush/Bush 5", 1.2f, 1.35f), .2f, 5.25f);
   Plant(plants, cross, ("Bush/Bush 2", .9f, 1.0f), -1.0f, 5.35f);
   Plant(plants, cross, ("Flower/Flower 27", .5f, .6f), -2.6f, 4.3f); Plant(plants, cross, ("Flower/Flower 29", .45f, .55f), -.6f, 4.15f);

   // glass: a faint cool tint in the opening, so the garden reads as "outside, behind a window"
   var glassPath = Out + "Materials/Garden_Glass.mat"; var glass = AssetDatabase.LoadAssetAtPath<Material>(glassPath);
   if (glass == null) { glass = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(glass, glassPath); }
   glass.SetFloat("_Surface", 1); glass.SetFloat("_Blend", 0); glass.SetColor("_BaseColor", new Color(.82f, .92f, 1f, .13f)); glass.SetFloat("_ZWrite", 0); glass.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); glass.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
   glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); glass.SetOverrideTag("RenderType", "Transparent"); glass.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent; EditorUtility.SetDirty(glass);
   var pane = GameObject.CreatePrimitive(PrimitiveType.Quad); pane.name = "Window glass"; Object.DestroyImmediate(pane.GetComponent<Collider>()); pane.transform.SetParent(root.transform, false);
   pane.transform.localPosition = new Vector3(0, 1.64f, 2.98f); pane.transform.localScale = new Vector3(2.4f, 1.34f, 1); var gr = pane.GetComponent<MeshRenderer>(); gr.sharedMaterial = glass; gr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; gr.receiveShadows = false;

   root.AddComponent<IndieFounder.ThreeD.GardenSway>();
   EditorSceneManager.MarkSceneDirty(root.scene);
   Debug.Log("Garden built: " + plants.transform.childCount + " plants.");
  }

  // --- helpers
  static GameObject Plant(GameObject parent, Mesh cross, (string tex, float hMin, float hMax) p, float x, float z) {
   var tex = LoadTex(Pack + p.tex + ".png"); if (tex == null) { Debug.LogWarning("Garden: missing " + p.tex); return null; }
   var mat = Foliage(p.tex, tex);
   float h = R(p.hMin, p.hMax), w = h * tex.width / tex.height;
   var go = new GameObject(Path.GetFileName(p.tex)); go.transform.SetParent(parent.transform, false);
   go.transform.localPosition = new Vector3(x, Top, z); go.transform.localRotation = Quaternion.Euler(0, R(0, 60), 0); go.transform.localScale = new Vector3(w, h, w);
   go.AddComponent<MeshFilter>().sharedMesh = cross; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
   mr.shadowCastingMode = h > .5f ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
   return go;
  }
  static Texture2D LoadTex(string path) {
   var imp = AssetImporter.GetAtPath(path) as TextureImporter; if (imp == null) return null;
   if (!imp.alphaIsTransparency || !imp.mipMapsPreserveCoverage || imp.maxTextureSize > 512 || imp.wrapMode != TextureWrapMode.Clamp) {
    imp.alphaIsTransparency = true; imp.mipMapsPreserveCoverage = true; imp.alphaTestReferenceValue = .45f; imp.maxTextureSize = 512; imp.wrapMode = TextureWrapMode.Clamp; imp.SaveAndReimport();
   }
   return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
  }
  static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
  static Material Foliage(string key, Texture2D tex) {
   string path = Out + "Materials/Garden_" + key.Replace('/', '_').Replace(' ', '_') + ".mat";
   var m = AssetDatabase.LoadAssetAtPath<Material>(path);
   var sh = Shader.Find("IndieFounder/GardenPortalLit");
   if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); } else m.shader = sh;
   m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", Color.white); m.SetFloat("_Cutoff", .45f); m.SetFloat("_Wrap", .45f);
   EditorUtility.SetDirty(m); return m;
  }
  static Material Lit(string name, string albedo, string normal, Color tint, float tiling) {
   string path = Out + "Materials/" + name + ".mat";
   var m = AssetDatabase.LoadAssetAtPath<Material>(path);
   var sh = Shader.Find("IndieFounder/GardenPortalLit");
   if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); } else m.shader = sh;
   m.SetColor("_BaseColor", tint); m.SetFloat("_Cutoff", 0); m.SetFloat("_Wrap", .15f);
   if (albedo != null) { var ti = AssetImporter.GetAtPath(albedo) as TextureImporter; if (ti != null && ti.maxTextureSize > 1024) { ti.maxTextureSize = 1024; ti.SaveAndReimport(); } m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(albedo)); m.SetTextureScale("_BaseMap", Vector2.one * tiling); }
   if (normal != null) { var ni = AssetImporter.GetAtPath(normal) as TextureImporter; if (ni != null && (ni.textureType != TextureImporterType.NormalMap || ni.maxTextureSize > 1024)) { ni.textureType = TextureImporterType.NormalMap; ni.maxTextureSize = 1024; ni.SaveAndReimport(); } }
   EditorUtility.SetDirty(m); return m;
  }
  static GameObject Box(GameObject parent, string name, float x, float y, float z, float sx, float sy, float sz, Material m) {
   var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = name; Object.DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(parent.transform, false);
   g.transform.localPosition = new Vector3(x, y, z); g.transform.localScale = new Vector3(sx, sy, sz); g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
  }
  /// <summary>A flat ground quad whose UVs follow world metres, so the texture keeps its scale on any size.</summary>
  static void Plane(GameObject parent, string name, float x0, float z0, float x1, float z1, Material m) {
   var mesh = new Mesh { name = name };
   mesh.vertices = new[] { new Vector3(x0, Top + .002f, z0), new Vector3(x0, Top + .002f, z1), new Vector3(x1, Top + .002f, z1), new Vector3(x1, Top + .002f, z0) };
   mesh.uv = new[] { new Vector2(x0, z0) * .5f, new Vector2(x0, z1) * .5f, new Vector2(x1, z1) * .5f, new Vector2(x1, z0) * .5f };
   mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 }; mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
   var path = Out + name.Replace(' ', '_') + "_Mesh.asset"; AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(mesh, path);
   var g = new GameObject(name); g.transform.SetParent(parent.transform, false); g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = m;
  }
  /// <summary>Three vertical cards at 0/60/120°, 1×1, pivot at the bottom centre. Normals point up, so foliage lights evenly from every side.</summary>
  static Mesh CrossMesh() {
   var path = Out + "GardenCross.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (m != null) return m;
   var v = new List<Vector3>(); var uv = new List<Vector2>(); var n = new List<Vector3>(); var t = new List<int>();
   for (int k = 0; k < 3; k++) {
    var dir = Quaternion.Euler(0, k * 60, 0) * Vector3.right * .5f; int b = v.Count;
    v.Add(-dir); v.Add(-dir + Vector3.up); v.Add(dir + Vector3.up); v.Add(dir);
    uv.Add(new Vector2(0, 0)); uv.Add(new Vector2(0, 1)); uv.Add(new Vector2(1, 1)); uv.Add(new Vector2(1, 0));
    for (int q = 0; q < 4; q++) n.Add(Vector3.up);
    t.AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 });
   }
   m = new Mesh { name = "GardenCross" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetNormals(n); m.SetTriangles(t, 0); m.RecalculateBounds(); m.RecalculateTangents();
   AssetDatabase.CreateAsset(m, path); return m;
  }
 }
}
