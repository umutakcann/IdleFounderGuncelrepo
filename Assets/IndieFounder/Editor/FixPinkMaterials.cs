// Indie Founder 3D — converts Built-in (Standard) materials of imported assets to URP/Lit
// and re-links their textures, so Asset Store packs stop rendering pink/purple.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class FixPinkMaterials
{
    [MenuItem("Indie Founder 3D/Fix Pink Materials (URP) in Selected Folder")]
    static void FixSelected()
    {
        string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(folder)) { EditorUtility.DisplayDialog("Fix Pink Materials", "Project penceresinde bir klasör seç (örn. Assets/civilian_girl).", "OK"); return; }
        if (!AssetDatabase.IsValidFolder(folder)) folder = Path.GetDirectoryName(folder).Replace('\\', '/');
        Fix(folder);
    }

    [MenuItem("Indie Founder 3D/Fix Pink Materials (URP) in All Imported Packs")]
    static void FixAll()
    {
        foreach (var dir in AssetDatabase.GetSubFolders("Assets"))
        {
            var n = Path.GetFileName(dir);
            if (n == "IndieFounder" || n == "Settings" || n == "Scenes" || n == "TutorialInfo") continue;
            Fix(dir);
        }
    }

    static void Fix(string root)
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) { Debug.LogError("[FixPink] URP/Lit shader not found"); return; }
        var texPaths = AssetDatabase.FindAssets("t:Texture2D", new[] { root }).Select(AssetDatabase.GUIDToAssetPath).ToArray();
        int done = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { root }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null || m.shader == lit || m.shader.name.StartsWith("Universal Render Pipeline")) continue;

            Texture main = Get(m, "_MainTex"), bump = Get(m, "_BumpMap"), metal = Get(m, "_MetallicGlossMap"), occ = Get(m, "_OcclusionMap"), emis = Get(m, "_EmissionMap");
            Color col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
            float gloss = m.HasProperty("_Glossiness") ? m.GetFloat("_Glossiness") : .5f;
            float metallic = m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : 0f;
            float mode = m.HasProperty("_Mode") ? m.GetFloat("_Mode") : 0f;

            // Fill missing slots by texture name: "<prefix>_Albedo/_Normal/_Metallic..."
            string key = Prefix(m.name);
            if (main == null) main = Find(texPaths, key, "albedo", "diffuse", "basecolor", "color", "_d");
            if (bump == null) bump = Find(texPaths, key, "normal", "_n");
            if (metal == null) metal = Find(texPaths, key, "metallic", "metal");

            m.shader = lit;
            if (main) m.SetTexture("_BaseMap", main);
            m.SetColor("_BaseColor", col);
            if (bump) { MakeNormal(bump); m.SetTexture("_BumpMap", bump); m.EnableKeyword("_NORMALMAP"); }
            if (metal) { m.SetTexture("_MetallicGlossMap", metal); m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1f); }
            else { m.SetFloat("_Smoothness", gloss); m.SetFloat("_Metallic", metallic); }
            if (occ) { m.SetTexture("_OcclusionMap", occ); m.EnableKeyword("_OCCLUSIONMAP"); }
            if (emis) { m.SetTexture("_EmissionMap", emis); m.EnableKeyword("_EMISSION"); }

            string ln = m.name.ToLowerInvariant();
            bool cutout = mode == 1 || ln.Contains("hair") || ln.Contains("lash") || ln.Contains("lahes") || ln.Contains("leaf") || ln.Contains("plant");
            if (cutout)
            {
                m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", .4f); m.EnableKeyword("_ALPHATEST_ON");
                m.SetFloat("_Cull", 0); // double-sided for hair/leaves
            }
            EditorUtility.SetDirty(m);
            done++;
            Debug.Log($"[FixPink] {path} -> URP/Lit (base:{(main ? main.name : "-")}, normal:{(bump ? bump.name : "-")}, metal:{(metal ? metal.name : "-")}{(cutout ? ", cutout" : "")})");
        }
        // Keep phone builds light: cap huge textures at 2048.
        foreach (var tp in texPaths)
            if (AssetImporter.GetAtPath(tp) is TextureImporter ti && ti.maxTextureSize > 2048) { ti.maxTextureSize = 2048; ti.SaveAndReimport(); }
        AssetDatabase.SaveAssets();
        Debug.Log($"[FixPink] {root}: {done} material(s) converted to URP");
    }

    static Texture Get(Material m, string p) => m.HasProperty(p) ? m.GetTexture(p) : null;

    static string Prefix(string matName)
    {
        var n = matName.ToLowerInvariant();
        int i = n.IndexOfAny(new[] { '_', ' ', '-' });
        n = i > 0 ? n.Substring(0, i) : n;
        return n.Length > 4 ? n.Substring(0, 4) : n; // "eyelahes" ~ "eyelashes"
    }

    static Texture Find(string[] paths, string key, params string[] kinds)
    {
        foreach (var k in kinds)
            foreach (var p in paths)
            {
                var n = Path.GetFileNameWithoutExtension(p).ToLowerInvariant();
                if (n.StartsWith(key) && n.Contains(k) && !(k == "metal" && n.Contains("normal")))
                    return AssetDatabase.LoadAssetAtPath<Texture>(p);
            }
        return null;
    }

    static void MakeNormal(Texture t)
    {
        if (AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) is TextureImporter ti && ti.textureType != TextureImporterType.NormalMap)
        { ti.textureType = TextureImporterType.NormalMap; ti.SaveAndReimport(); }
    }
}
