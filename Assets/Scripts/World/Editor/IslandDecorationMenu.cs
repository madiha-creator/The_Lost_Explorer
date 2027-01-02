using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace LostExplorer.EditorTools
{
    /// <summary>
    /// Menu: Screens > Island > Add Decoration. It puts the jungle into the open Island scene, under one object
    /// named "Decoration". Running it again replaces only that object. Ctrl+Z takes everything back.
    /// The rules are in DecorationRules, DecorationPath and DecorationPlanner.
    /// </summary>
    public static class IslandDecorationMenu
    {
        private const string IslandPath = "Assets/Screens/Island/Scenes/Island.unity";
        private const string ModelFolder =
            "Assets/Screens/RealisticTest/Imported/Lost_Explorer_Realistic/Nature/Awake/";
        private const string MaterialFolder = "Assets/Screens/RealisticTest/MaterialsGallery/";
        private const string RootName = "Decoration";
        private const string StonesName = "Symbol Stones";
        private const string UndoName = "Add Decoration";
        private const float SoilMetres = 3f; // The soil texture repeats after this length.

        [MenuItem("Screens/Island/Add Decoration")]
        public static void AddDecoration()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Decoration] Stop Play mode first.");
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != IslandPath)
            {
                Debug.LogError("[Decoration] Click Screens > Island > Open Island Scene first.");
                return;
            }
            Dictionary<DecorationKind, GameObject> models = LoadModels();
            Dictionary<string, Material> materials = LoadMaterials(models);
            if (models == null || materials == null) return; // The missing file has its own error.

            var root = new GameObject(RootName);
            Mesh path = AddPath(root.transform, materials["soil"]);
            IReadOnlyList<DecorationItem> items = DecorationPlanner.Plan();
            AddItems(root.transform, items, models, materials);

            // The real triangles of the imported models, not the numbers in DecorationRules.
            long triangles = CountTriangles(root);
            if (triangles > DecorationRules.MaxTriangles)
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(path);
                Debug.LogError("[Decoration] Nothing changed: " + triangles + " triangles are too many. The limit is "
                    + DecorationRules.MaxTriangles + ".");
                return;
            }

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(UndoName);
            int undoGroup = Undo.GetCurrentGroup();
            RemoveOld(scene, root);
            Undo.RegisterCreatedObjectUndo(path, UndoName);
            Undo.RegisterCreatedObjectUndo(root, UndoName);
            bool turned = TurnStones(scene);
            Undo.CollapseUndoOperations(undoGroup);

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Decoration] The jungle is ready: " + items.Count + " objects and a path, " + triangles
                + " triangles." + (turned ? " The Symbol Stones now look at the camera." : "") + " Save the scene.", root);
        }

        private static Dictionary<DecorationKind, GameObject> LoadModels()
        {
            var models = new Dictionary<DecorationKind, GameObject>();
            foreach (DecorationModel model in DecorationRules.Models)
            {
                string path = ModelFolder + model.File + ".fbx";
                var file = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (file == null)
                {
                    Debug.LogError("[Decoration] The model is missing: " + path);
                    return null;
                }
                models[model.Kind] = file;
            }
            return models;
        }

        // The gallery material for each material name in the models, and the soil of the path.
        private static Dictionary<string, Material> LoadMaterials(Dictionary<DecorationKind, GameObject> models)
        {
            if (models == null) return null;
            var names = new HashSet<string> { "soil" };
            foreach (GameObject model in models.Values)
            foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>())
            foreach (Material material in renderer.sharedMaterials)
                if (material != null) names.Add(material.name);

            var materials = new Dictionary<string, Material>();
            foreach (string name in names)
            {
                string path = MaterialFolder + name + ".mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null)
                {
                    Debug.LogError("[Decoration] The material is missing: " + path);
                    return null;
                }
                materials[name] = material;
            }
            return materials;
        }

        private static void AddItems(Transform root, IReadOnlyList<DecorationItem> items,
            Dictionary<DecorationKind, GameObject> models, Dictionary<string, Material> materials)
        {
            var folders = new Dictionary<DecorationKind, Transform>();
            foreach (DecorationItem item in items)
            {
                if (!folders.TryGetValue(item.Kind, out Transform folder))
                {
                    folder = new GameObject(item.Kind.ToString()).transform;
                    folder.SetParent(root, false);
                    folders[item.Kind] = folder;
                }
                AddItem(folder, item, models[item.Kind], materials);
            }
        }

        private static void AddItem(Transform folder, DecorationItem item, GameObject file,
            Dictionary<string, Material> materials)
        {
            DecorationModel model = DecorationRules.Model(item.Kind);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(file, folder);
            go.name = item.Kind + " " + folder.childCount;
            go.transform.position = new Vector3(item.X, 0f, item.Z);
            go.transform.rotation = Quaternion.Euler(0f, item.Turn, 0f);
            go.transform.localScale *= item.Size;

            Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            Bounds box = renderers[0].bounds;
            foreach (Renderer renderer in renderers)
            {
                box.Encapsulate(renderer.bounds);
                UseGalleryMaterials(renderer, materials);
                if (!model.IsSmallPlant) continue;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
            // The bottom goes a little into the ground, so nothing floats.
            go.transform.position += Vector3.up * (-model.Below * item.Size - box.min.y);
        }

        private static void UseGalleryMaterials(Renderer renderer, Dictionary<string, Material> materials)
        {
            Material[] used = renderer.sharedMaterials;
            for (int i = 0; i < used.Length; i++)
                if (used[i] != null) used[i] = materials[used[i].name];
            renderer.sharedMaterials = used;
        }

        private static Mesh AddPath(Transform root, Material soil)
        {
            GroundPoint[] edges = DecorationPath.Edges();
            var points = new Vector3[edges.Length];
            var normals = new Vector3[edges.Length];
            var tangents = new Vector4[edges.Length];
            var uv = new Vector2[edges.Length];
            for (int i = 0; i < edges.Length; i++)
            {
                points[i] = new Vector3(edges[i].X, DecorationPath.Height, edges[i].Z);
                normals[i] = Vector3.up;
                tangents[i] = new Vector4(1f, 0f, 0f, -1f);
                // From the place in the world, so the path looks the same where it crosses itself.
                uv[i] = new Vector2(edges[i].X, edges[i].Z) / SoilMetres;
            }
            var mesh = new Mesh { name = "Decoration Path", vertices = points, normals = normals };
            mesh.tangents = tangents;
            mesh.uv = uv;
            mesh.triangles = DecorationPath.Triangles(edges);
            mesh.RecalculateBounds();

            var go = new GameObject("Path", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = soil;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return mesh;
        }

        private static long CountTriangles(GameObject root)
        {
            long corners = 0;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>())
                for (int part = 0; filter.sharedMesh != null && part < filter.sharedMesh.subMeshCount; part++)
                    corners += filter.sharedMesh.GetIndexCount(part);
            return corners / 3;
        }

        private static void RemoveOld(Scene scene, GameObject keep)
        {
            foreach (GameObject old in scene.GetRootGameObjects())
            {
                if (old == keep || old.name != RootName) continue;
                Transform path = old.transform.Find("Path");
                Mesh mesh = path != null && path.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                Undo.DestroyObjectImmediate(old);
                // Only the scene owns this mesh. Never remove a mesh that is a file.
                if (mesh != null && !EditorUtility.IsPersistent(mesh)) Undo.DestroyObjectImmediate(mesh);
            }
        }

        // Only if nobody turned the stones since IslandSceneBuilder.
        // WorldController measures every symbol when the game starts, so E follows the new places.
        private static bool TurnStones(Scene scene)
        {
            foreach (GameObject stones in scene.GetRootGameObjects())
            {
                if (stones.name != StonesName) continue;
                float turn = stones.transform.eulerAngles.y;
                if (Mathf.Abs(Mathf.DeltaAngle(turn, DecorationRules.OldStonesTurn)) > 0.5f) return false;
                Undo.RecordObject(stones.transform, UndoName);
                stones.transform.rotation = Quaternion.Euler(0f, DecorationRules.NewStonesTurn, 0f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(stones.transform);
                return true;
            }
            Debug.LogWarning("[Decoration] The object \"" + StonesName + "\" is missing, so it was not turned.");
            return false;
        }
    }
}
