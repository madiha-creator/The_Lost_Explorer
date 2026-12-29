// The Lost Explorer - one-click material setup for the realistic models.
// Unity menu:  Tools > Lost Explorer > Set Up Realistic Materials
// It creates the Awake and Asleep materials from the Textures folder and
// connects them to every FBX in this pack. Running it again is safe.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class LostExplorerMaterialSetup
{
    class Row
    {
        public string name, baseMap, normalMap, alpha; public float normalScale, metallic, smoothness, emission; public Color color, emissionColor; public bool emissionUsesMap;
        public Row(string n, string b, string nm, float ns, string a, float me, float sm, Color c, float e, Color ec, bool em)
        { name = n; baseMap = b; normalMap = nm; normalScale = ns; alpha = a; metallic = me; smoothness = sm; color = c; emission = e; emissionColor = ec; emissionUsesMap = em; }
    }

    static readonly Row[] Awake =
    {
        new Row("bark","bark_moss.jpg","bark_n.jpg",1.2f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("barkplain","bark.jpg","bark_n.jpg",1.2f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("bird","","",1f,"opaque",0.0f,0.5f,new Color(1.0f,0.5f,0.14f),0.55f,new Color(1.0f,0.42f,0.08f),false),
        new Row("blanket","blanket.jpg","blanket_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("canvas","canvas.jpg","canvas_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("cyan","crystal_cyan.jpg","crystal_n.jpg",1.0f,"opaque",0.0f,0.88f,new Color(1f,1f,1f),0.9f,new Color(1f,1f,1f),true),
        new Row("dark","","",1f,"opaque",0.0f,0.4f,new Color(0.012f,0.01f,0.009f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("emerald","","",1f,"opaque",0.0f,0.94f,new Color(0.0f,0.3f,0.12f),0.25f,new Color(0.0f,0.5f,0.2f),false),
        new Row("enamel","","",1f,"opaque",0.0f,0.75f,new Color(0.1f,0.03f,0.22f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("eye","eye.png","",1f,"opaque",0.0f,0.92f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("eyeglow","","",1f,"opaque",0.0f,0.15f,new Color(0.1f,0.8f,1.0f),7.0f,new Color(0.1f,0.75f,1.0f),false),
        new Row("felt","felt.jpg","felt_n.jpg",0.7f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("fern","fern.png","",1f,"clip",0.0f,0.4f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("flowers","flowers.png","",1f,"clip",0.0f,0.4f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("foam","","",1f,"opaque",0.0f,0.4f,new Color(0.85f,0.93f,0.96f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("glow","","",1f,"opaque",0.0f,0.6f,new Color(1.0f,0.45f,0.08f),2.6f,new Color(1.0f,0.42f,0.08f),false),
        new Row("gold","gold.jpg","gold_n.jpg",1.0f,"opaque",1.0f,0.6f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("grass","grass.png","",1f,"clip",0.0f,0.3f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("ground","grassground.jpg","moss_n.jpg",0.6f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("hair","hair.jpg","hair_n.jpg",1.0f,"opaque",0.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("iron","iron.jpg","iron_n.jpg",1.0f,"opaque",1.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("ivy","ivy.png","",1f,"clip",0.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("jacket","jacket.jpg","jacket_n.jpg",0.45f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("leather","leather.jpg","leather_n.jpg",0.35f,"opaque",0.0f,0.45f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("leaves","leaves.png","",1f,"clip",0.0f,0.45f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("moss","moss.jpg","moss_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("mountain","mountain.jpg","mountain_n.jpg",0.8f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("page","page.jpg","",1f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("palm","palm.png","",1f,"clip",0.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("pants","pants.jpg","pants_n.jpg",0.45f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("path","soil.jpg","moss_n.jpg",0.5f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("pine","pine.png","",1f,"clip",0.0f,0.4f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("portal","portal.png","",1f,"blend",0.0f,0.4f,new Color(1f,1f,1f),2.2f,new Color(1f,1f,1f),true),
        new Row("rock","rock.jpg","rock_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("rope","rope.jpg","rope_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("scarf","scarf.jpg","scarf_n.jpg",0.8f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("shirt","shirt.jpg","shirt_n.jpg",0.6f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("skin","skin.jpg","",1f,"opaque",0.0f,0.48f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("soil","soil.jpg","moss_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("stone","stone.jpg","stone_n.jpg",1.1f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("violet","crystal_violet.jpg","crystal_n.jpg",1.0f,"opaque",0.0f,0.88f,new Color(1f,1f,1f),0.7f,new Color(1f,1f,1f),true),
        new Row("water","water.jpg","water_n.jpg",0.6f,"opaque",0.0f,0.95f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("waterfall","waterfall.png","",1f,"blend",0.0f,0.8f,new Color(1f,1f,1f),0.15f,new Color(1f,1f,1f),true),
        new Row("wood","wood.jpg","wood_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
    };

    static readonly Row[] Asleep =
    {
        new Row("bark","bark_asleep.jpg","bark_n.jpg",1.2f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("barkplain","bark_asleep.jpg","bark_n.jpg",1.2f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("bird","","",1f,"opaque",0.0f,0.5f,new Color(1.0f,0.5f,0.14f),0.2f,new Color(1.0f,0.42f,0.08f),false),
        new Row("blanket","blanket.jpg","blanket_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("canvas","canvas.jpg","canvas_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("cyan","crystal_cyan.jpg","crystal_n.jpg",1.0f,"opaque",0.0f,0.88f,new Color(1f,1f,1f),0.9f,new Color(1f,1f,1f),true),
        new Row("dark","","",1f,"opaque",0.0f,0.4f,new Color(0.012f,0.01f,0.009f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("emerald","","",1f,"opaque",0.0f,0.94f,new Color(0.0f,0.3f,0.12f),0.25f,new Color(0.0f,0.5f,0.2f),false),
        new Row("enamel","","",1f,"opaque",0.0f,0.75f,new Color(0.1f,0.03f,0.22f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("eye","eye.png","",1f,"opaque",0.0f,0.92f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("eyeglow","","",1f,"opaque",0.0f,0.15f,new Color(0.1f,0.8f,1.0f),7.0f,new Color(0.1f,0.75f,1.0f),false),
        new Row("felt","felt.jpg","felt_n.jpg",0.7f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("fern","fern_asleep.png","",1f,"clip",0.0f,0.4f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("flowers","flowers.png","",1f,"clip",0.0f,0.4f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("foam","","",1f,"opaque",0.0f,0.4f,new Color(0.85f,0.93f,0.96f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("glow","","",1f,"opaque",0.0f,0.6f,new Color(0.1f,0.09f,0.1f),0f,new Color(1.0f,0.42f,0.08f),false),
        new Row("gold","gold.jpg","gold_n.jpg",1.0f,"opaque",1.0f,0.6f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("grass","grass_asleep.png","",1f,"clip",0.0f,0.3f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("ground","grassground_asleep.jpg","moss_n.jpg",0.6f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("hair","hair.jpg","hair_n.jpg",1.0f,"opaque",0.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("iron","iron.jpg","iron_n.jpg",1.0f,"opaque",1.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("ivy","ivy_asleep.png","",1f,"clip",0.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("jacket","jacket.jpg","jacket_n.jpg",0.45f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("leather","leather.jpg","leather_n.jpg",0.35f,"opaque",0.0f,0.45f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("leaves","leaves.png","",1f,"clip",0.0f,0.45f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("moss","moss_asleep.jpg","moss_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("mountain","mountain_asleep.jpg","mountain_n.jpg",0.8f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("page","page.jpg","",1f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("palm","palm_asleep.png","",1f,"clip",0.0f,0.5f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("pants","pants.jpg","pants_n.jpg",0.45f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("path","soil_asleep.jpg","moss_n.jpg",0.5f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("pine","pine_asleep.png","",1f,"clip",0.0f,0.4f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("portal","portal.png","",1f,"blend",0.0f,0.4f,new Color(1f,1f,1f),2.2f,new Color(1f,1f,1f),true),
        new Row("rock","rock_asleep.jpg","rock_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("rope","rope.jpg","rope_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("scarf","scarf.jpg","scarf_n.jpg",0.8f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("shirt","shirt.jpg","shirt_n.jpg",0.6f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("skin","skin.jpg","",1f,"opaque",0.0f,0.48f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("soil","soil.jpg","moss_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("stone","stone_asleep.jpg","stone_n.jpg",1.1f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("violet","crystal_violet.jpg","crystal_n.jpg",1.0f,"opaque",0.0f,0.88f,new Color(1f,1f,1f),0.7f,new Color(1f,1f,1f),true),
        new Row("water","water.jpg","water_n.jpg",0.6f,"opaque",0.0f,0.95f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
        new Row("waterfall","waterfall.png","",1f,"blend",0.0f,0.8f,new Color(1f,1f,1f),0.15f,new Color(1f,1f,1f),true),
        new Row("wood","wood_asleep.jpg","wood_n.jpg",1.0f,"opaque",0.0f,0.15f,new Color(1f,1f,1f),0.0f,new Color(1.0f,1.0f,1.0f),false),
    };

    [MenuItem("Tools/Lost Explorer/Set Up Realistic Materials")]
    public static void Run()
    {
        string root = FindRoot();
        if (root == null) { Debug.LogError("Lost Explorer: could not find the pack folder. Keep the Editor and Textures folders together."); return; }

        bool urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null;
        Shader shader = Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard");
        if (shader == null) { Debug.LogError("Lost Explorer: this project does not use URP or the Built-in pipeline, so materials were not made."); return; }

        PrepareTextures(root);
        Dictionary<string, Material> awake = MakeMaterials(root, "Materials_Awake", Awake, shader, urp);
        Dictionary<string, Material> asleep = MakeMaterials(root, "Materials_Asleep", Asleep, shader, urp);
        AssetDatabase.SaveAssets();

        int models = 0, missing = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { root }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) continue;
            Dictionary<string, Material> set = path.Contains("_Asleep") ? asleep : awake;
            foreach (Object sub in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                Material m = sub as Material;
                if (m == null) continue;
                Material target;
                if (set.TryGetValue(m.name, out target)) importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), m.name), target);
                else { missing++; Debug.LogWarning("Lost Explorer: no material called '" + m.name + "' for " + path); }
            }
            // Materials that are already remapped are not sub-assets any more, so refresh those too.
            foreach (KeyValuePair<AssetImporter.SourceAssetIdentifier, Object> pair in importer.GetExternalObjectMap())
            {
                Material target;
                if (pair.Key.type == typeof(Material) && set.TryGetValue(pair.Key.name, out target)) importer.AddRemap(pair.Key, target);
            }
            importer.SaveAndReimport();
            models++;
        }
        Debug.Log("Lost Explorer: " + awake.Count + " awake and " + asleep.Count + " asleep materials ready, " + models + " models connected, " + missing + " missing.");
    }

    static string FindRoot()
    {
        foreach (string guid in AssetDatabase.FindAssets("LostExplorerMaterialSetup t:MonoScript"))
        {
            string editorFolder = Path.GetDirectoryName(AssetDatabase.GUIDToAssetPath(guid)).Replace('\\', '/');
            string root = Path.GetDirectoryName(editorFolder).Replace('\\', '/');
            if (AssetDatabase.IsValidFolder(root + "/Textures")) return root;
        }
        return null;
    }

    static void PrepareTextures(string root)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { root + "/Textures" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter t = AssetImporter.GetAtPath(path) as TextureImporter;
            if (t == null) continue;
            bool changed = false;
            if (Path.GetFileNameWithoutExtension(path).EndsWith("_n"))
            {
                if (t.textureType != TextureImporterType.NormalMap) { t.textureType = TextureImporterType.NormalMap; changed = true; }
            }
            else if (path.EndsWith(".png"))
            {
                if (!t.alphaIsTransparency) { t.alphaIsTransparency = true; changed = true; }
                if (!t.mipMapsPreserveCoverage) { t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = 0.45f; changed = true; }
            }
            if (changed) t.SaveAndReimport();
        }
    }

    static Dictionary<string, Material> MakeMaterials(string root, string folder, Row[] rows, Shader shader, bool urp)
    {
        if (!AssetDatabase.IsValidFolder(root + "/" + folder)) AssetDatabase.CreateFolder(root, folder);
        Dictionary<string, Material> result = new Dictionary<string, Material>();
        foreach (Row r in rows)
        {
            string path = root + "/" + folder + "/" + r.name + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
            else m.shader = shader;

            Texture2D baseMap = Load(root, r.baseMap), normal = Load(root, r.normalMap);
            m.SetTexture(urp ? "_BaseMap" : "_MainTex", baseMap);
            m.SetColor(urp ? "_BaseColor" : "_Color", r.color.gamma);
            m.SetFloat("_Metallic", r.metallic);
            m.SetFloat(urp ? "_Smoothness" : "_Glossiness", r.smoothness);
            m.SetTexture("_BumpMap", normal);
            m.SetFloat("_BumpScale", r.normalScale);
            Keyword(m, "_NORMALMAP", normal != null);

            bool glow = r.emission > 0f;
            Keyword(m, "_EMISSION", glow);
            m.SetColor("_EmissionColor", r.emissionColor * r.emission);
            m.SetTexture("_EmissionMap", r.emissionUsesMap ? baseMap : null);
            m.globalIlluminationFlags = glow ? MaterialGlobalIlluminationFlags.BakedEmissive : MaterialGlobalIlluminationFlags.EmissiveIsBlack;

            SetAlpha(m, r.alpha, urp);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            result[r.name] = m;
        }
        return result;
    }

    static void SetAlpha(Material m, string mode, bool urp)
    {
        bool clip = mode == "clip", blend = mode == "blend";
        m.SetFloat("_Cutoff", 0.45f);
        Keyword(m, "_ALPHATEST_ON", clip);
        if (urp)
        {
            m.SetFloat("_AlphaClip", clip ? 1f : 0f);
            m.SetFloat("_Surface", blend ? 1f : 0f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_Cull", clip || blend ? 0f : 2f); // 0 = show both sides of leaves
            Keyword(m, "_SURFACE_TYPE_TRANSPARENT", blend);
        }
        else
        {
            m.SetFloat("_Mode", clip ? 1f : blend ? 2f : 0f);
            Keyword(m, "_ALPHABLEND_ON", blend);
        }
        m.SetFloat("_SrcBlend", blend ? (float)UnityEngine.Rendering.BlendMode.SrcAlpha : (float)UnityEngine.Rendering.BlendMode.One);
        m.SetFloat("_DstBlend", blend ? (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha : (float)UnityEngine.Rendering.BlendMode.Zero);
        m.SetFloat("_ZWrite", blend ? 0f : 1f);
        m.SetOverrideTag("RenderType", blend ? "Transparent" : clip ? "TransparentCutout" : "Opaque");
        m.renderQueue = blend ? 3000 : clip ? 2450 : -1;
    }

    static Texture2D Load(string root, string file)
    {
        if (string.IsNullOrEmpty(file)) return null;
        Texture2D t = AssetDatabase.LoadAssetAtPath<Texture2D>(root + "/Textures/" + file);
        if (t == null) Debug.LogWarning("Lost Explorer: texture not found: " + file);
        return t;
    }

    static void Keyword(Material m, string key, bool on) { if (on) m.EnableKeyword(key); else m.DisableKeyword(key); }
}
#endif
