using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LostExplorer.EnemyTools
{
    public static class GuardianSceneSetup
    {
        private const string ModelPath =
            "Assets/Screens/RealisticTest/Imported/Lost_Explorer_Realistic/Characters/RealGuardian_Rigged.fbx";
        private const string MatDir = "Assets/Screens/RealisticTest/MaterialsGallery/";
        private const string RootName = "Echo Guardian";
        private const float Height = 2.4f;
        private static readonly Vector3 Position = new Vector3(0f, 0f, 14f); // in front of the Ancient Gate

        [MenuItem("Screens/Island/Add Guardian")]
        public static void Add()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.name != SceneNames.Island)
            {
                Debug.LogError("[Guardian] Stop Play mode and open the Island scene first.");
                return;
            }
            if (GameObject.Find(RootName) != null)
            {
                Debug.LogWarning("[Guardian] The guardian is already in the scene.");
                return;
            }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (prefab == null)
            {
                Debug.LogError("[Guardian] Missing model: " + ModelPath);
                return;
            }

            var root = new GameObject(RootName);
            root.transform.position = Position;
            root.transform.rotation = Quaternion.Euler(0f, 180f, 0f); // It waits with its face to the player.

            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            model.transform.SetParent(root.transform, false);
            model.transform.localRotation = Quaternion.identity; // Like the explorer: it looks where it walks.
            AssignMaterials(model);
            FitToGround(model);

            var body = root.AddComponent<CharacterController>();
            body.height = Height;
            body.radius = 0.6f;
            body.center = new Vector3(0f, Height / 2f, 0f);

            var controller = root.AddComponent<GuardianController>(); // also adds GuardianHealth
            controller.patrolPoints = new[]
            {
                MakePoint("Guardian Point A", Position + Vector3.left * 4f),
                MakePoint("Guardian Point B", Position + Vector3.right * 4f)
            };
            var player = Object.FindAnyObjectByType<LostExplorer.Island.IslandPlayerController>();
            if (player != null) controller.player = player.transform;
            root.AddComponent<GuardianFight>().Setup(model.transform);

            if (Object.FindAnyObjectByType<ProgressManager>() == null)
                new GameObject("ProgressManager").AddComponent<ProgressManager>();
            if (Object.FindAnyObjectByType<GameOverController>() == null)
                new GameObject("GameOver").AddComponent<GameOverController>();

            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Guardian] Added. Save the scene with Ctrl+S.");
        }

        private static Transform MakePoint(string name, Vector3 position)
        {
            var point = new GameObject(name);
            point.transform.position = position;
            return point.transform;
        }

        private static void FitToGround(GameObject model)
        {
            var renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;
            model.transform.localScale *= Height / GetBounds(renderers).size.y;
            model.transform.position += Vector3.up * (Position.y - GetBounds(renderers).min.y);
        }

        private static Bounds GetBounds(Renderer[] renderers)
        {
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
            return bounds;
        }

        private static void AssignMaterials(GameObject model)
        {
            foreach (Renderer r in model.GetComponentsInChildren<Renderer>())
            {
                Material[] materials = r.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    if (materials[i] == null) continue;
                    var found = AssetDatabase.LoadAssetAtPath<Material>(MatDir + materials[i].name + ".mat");
                    if (found != null) materials[i] = found;
                }
                r.sharedMaterials = materials;
            }
        }
    }
}
