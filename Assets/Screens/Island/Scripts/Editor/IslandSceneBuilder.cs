using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

namespace LostExplorer.Island.Editor
{
    public static class IslandSceneBuilder
    {
        private const string ScenePath = "Assets/Screens/Island/Scenes/Island.unity";
        private const string Imported = "Assets/Screens/RealisticTest/Imported/Lost_Explorer_Realistic/";
        private const string MatDir = "Assets/Screens/RealisticTest/MaterialsGallery/";

        [MenuItem("Screens/Island/Create Island Scene")]
        public static void Create()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Island] Stop Play mode first, then create the scene.");
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sun = new GameObject("Directional Light", typeof(Light));
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            var light = sun.GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.82f, 0.62f);
            light.intensity = 1.35f;
            RenderSettings.ambientLight = new Color(0.42f, 0.48f, 0.58f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.55f, 0.62f, 0.72f);
            RenderSettings.fogDensity = 0.008f;

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 6.5f, -17f);
            camGo.transform.LookAt(new Vector3(0f, 1.4f, -6f));
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.58f, 0.72f);
            cam.farClipPlane = 220f;

            // Ground
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Island Ground";
            ground.transform.localScale = new Vector3(6f, 1f, 6f);
            var gm = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "grassground.mat");
            if (gm != null) ground.GetComponent<Renderer>().sharedMaterial = gm;

            // Environment (Awake versions, sensible heights)
            Place(Imported + "Props/RealAncientGate.fbx", "Ancient Gate", new Vector3(0f, 0f, 20f), 9f, 180f);
            Place(Imported + "Props/RealShrine.fbx", "Shrine", new Vector3(-13f, 0f, 12f), 5f, 35f);
            Place(Imported + "Props/RealSpiritCage.fbx", "Spirit Cage", new Vector3(8f, 0f, 8f), 3.2f, -20f);
            Place(Imported + "Props/RealSymbolStones.fbx", "Symbol Stones", new Vector3(-8f, 0f, 2f), 2.4f, 15f);
            Place(Imported + "Nature/Awake/RealWaterfall_Awake.fbx", "Waterfall", new Vector3(18f, 0f, 18f), 11f, -35f);
            Place(Imported + "Nature/Awake/RealMountain_Awake.fbx", "Mountain", new Vector3(-26f, 0f, 34f), 24f, 20f);
            Place(Imported + "Nature/Awake/RealCliff_Awake.fbx", "Cliff", new Vector3(24f, 0f, 28f), 13f, -25f);
            Place(Imported + "Nature/Awake/RealTree_A_Awake.fbx", "Tree A", new Vector3(-16f, 0f, -2f), 7f, 0f);
            Place(Imported + "Nature/Awake/RealTree_B_Awake.fbx", "Tree B", new Vector3(15f, 0f, -4f), 7.5f, 70f);
            Place(Imported + "Nature/Awake/RealTree_C_Awake.fbx", "Tree C", new Vector3(-11f, 0f, 18f), 6.5f, 130f);
            Place(Imported + "Nature/Awake/RealPalm_Awake.fbx", "Palm", new Vector3(12f, 0f, 14f), 6f, 0f);
            Place(Imported + "Nature/Awake/RealPine_Awake.fbx", "Pine", new Vector3(-19f, 0f, 8f), 8f, 0f);
            Place(Imported + "Nature/Awake/RealRock_Large_Awake.fbx", "Rock Large", new Vector3(6f, 0f, -8f), 2.2f, 40f);
            Place(Imported + "Nature/Awake/RealRock_Medium_Awake.fbx", "Rock Medium", new Vector3(-6f, 0f, -10f), 1.5f, 0f);
            Place(Imported + "Nature/Awake/RealBush_Awake.fbx", "Bush", new Vector3(4f, 0f, 4f), 1.2f, 0f);
            Place(Imported + "Nature/Awake/RealFallenLog_Awake.fbx", "Fallen Log", new Vector3(-4f, 0f, 7f), 1f, 55f);
            Place(Imported + "Props/RealRoyalKey.fbx", "Royal Key", new Vector3(3f, 0.4f, 10f), 0.7f, 0f);
            Place(Imported + "Props/RealKingsCrest.fbx", "Kings Crest", new Vector3(-3f, 0.4f, 14f), 0.9f, 0f);

            // Player
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0f, -6f);
            var model = Place(Imported + "Characters/RealExplorer_Rigged.fbx", "Explorer Model",
                Vector3.zero, 1.85f, 0f, player.transform);
            var ctrl = player.AddComponent<IslandPlayerController>();
            ctrl.model = model != null ? model.transform : null;
            ctrl.followCamera = cam;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EnsureBuildSettings();
            Debug.Log("[Island] Scene created: " + ScenePath);
        }

        [MenuItem("Screens/Island/Open Island Scene")]
        public static void Open()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Island] Stop Play mode first, then open the scene.");
                return;
            }
            EditorSceneManager.OpenScene(ScenePath);
        }

        private static void EnsureBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == ScenePath);
            int idx = scenes.FindIndex(s => s.path.Contains("Loading"));
            scenes.Insert(idx >= 0 ? idx + 1 : scenes.Count, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static GameObject Place(string path, string name, Vector3 pos, float targetHeight,
            float yaw, Transform parent = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogWarning("[Island] Missing model: " + path);
                return null;
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = parent != null ? parent.position + pos : pos;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            AssignMaterials(go);
            NormalizeHeight(go, targetHeight);
            // Sit base on ground (player model base at player origin)
            var b = GetBounds(go);
            if (b.size.y > 0.001f)
            {
                float baseY = parent != null ? parent.position.y : pos.y;
                go.transform.position += Vector3.up * (baseY - b.min.y);
            }
            return go;
        }

        private static void NormalizeHeight(GameObject go, float targetHeight)
        {
            var b = GetBounds(go);
            if (b.size.y < 0.001f) return;
            float s = targetHeight / b.size.y;
            go.transform.localScale = go.transform.localScale * s;
        }

        private static Bounds GetBounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
            var b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }

        private static void AssignMaterials(GameObject go)
        {
            var cache = new Dictionary<string, Material>();
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;
                    string key = mats[i].name.Replace(" (Instance)", "").Trim();
                    if (!cache.TryGetValue(key, out var mat))
                    {
                        mat = AssetDatabase.LoadAssetAtPath<Material>(MatDir + key + ".mat");
                        cache[key] = mat;
                    }
                    if (mat != null) mats[i] = mat;
                }
                r.sharedMaterials = mats;
            }
        }
    }
}
