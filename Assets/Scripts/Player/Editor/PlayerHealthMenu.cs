using LostExplorer.Island;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LostExplorer.EditorTools
{
    public static class PlayerHealthMenu
    {
        private const string IslandPath = "Assets/Screens/Island/Scenes/Island.unity";
        private const string TestPath = "Assets/Scripts/Player/Scenes/PlayerHealthTest.unity";

        [MenuItem("Screens/Player Health/Create Test Scene")]
        public static void CreateTestScene()
        {
            TestSceneBuilder.Create(TestPath, typeof(PlayerHealth), typeof(HudController),
                typeof(GameOverController), typeof(PlayerHealthTester));
        }

        /// <summary>Adds only what is missing, so running it again is safe. It does not save the scene.</summary>
        [MenuItem("Screens/Island/Add Player Health")]
        public static void AddToIsland()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Health] Stop Play mode first.");
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != IslandPath)
            {
                Debug.LogError("[Health] Click Screens > Island > Open Island Scene first.");
                return;
            }
            var player = FindIn<IslandPlayerController>(scene);
            if (player == null)
            {
                Debug.LogError("[Health] There is no Player with an IslandPlayerController in the Island scene.");
                return;
            }

            bool changed = false;
            if (player.GetComponent<PlayerHealth>() == null)
            {
                Undo.AddComponent<PlayerHealth>(player.gameObject);
                changed = true;
            }
            changed |= AddIfMissing<HudController>(scene);
            changed |= AddIfMissing<GameOverController>(scene);

            if (!changed)
            {
                Debug.Log("[Health] Everything is already in the scene. Nothing changed.");
                return;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Health] The player health is ready. Save the scene, then press Play.");
        }

        private static bool AddIfMissing<T>(Scene scene) where T : Component
        {
            if (FindIn<T>(scene) != null) return false;
            var go = new GameObject(typeof(T).Name);
            go.AddComponent<T>();
            Undo.RegisterCreatedObjectUndo(go, "Add Player Health");
            return true;
        }

        // Also finds objects that are switched off, so they do not get a copy.
        private static T FindIn<T>(Scene scene) where T : Component
        {
            foreach (T found in Object.FindObjectsByType<T>(FindObjectsInactive.Include))
                if (found.gameObject.scene == scene) return found;
            return null;
        }
    }
}
