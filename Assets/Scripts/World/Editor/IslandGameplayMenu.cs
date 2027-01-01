using System.Collections.Generic;
using LostExplorer.Island;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LostExplorer.EditorTools
{
    /// <summary>
    /// Menu: Screens > Island > Add Gameplay. It adds the gameplay to the open Island scene.
    /// It adds only what is missing and never makes the scene again, so running it twice is safe.
    /// </summary>
    public static class IslandGameplayMenu
    {
        private const string IslandPath = "Assets/Screens/Island/Scenes/Island.unity";
        private const string BridgeModelPath =
            "Assets/Screens/RealisticTest/Imported/Lost_Explorer_Realistic/Props/RealVineBridge.fbx";
        private const string MaterialFolder = "Assets/Screens/RealisticTest/MaterialsGallery/";
        private const string UndoName = "Add Gameplay";

        // Between the Spirit Cage and the Shrine, and turned to the Shrine.
        private static readonly Vector3 BridgePosition = new Vector3(-6.1f, 0f, 10.7f);
        private const float BridgeTurn = 11f;
        private const float BridgeScale = 1.18f; // About 2 metres high and 6.3 metres long.

        [MenuItem("Screens/Island/Add Gameplay")]
        public static void AddGameplay()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[World] Stop Play mode first.");
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != IslandPath)
            {
                Debug.LogError("[World] Click Screens > Island > Open Island Scene first.");
                return;
            }
            var player = FindIn<IslandPlayerController>(scene);
            if (player == null)
            {
                Debug.LogError("[World] There is no Player with an IslandPlayerController in the Island scene.");
                return;
            }

            var changes = new List<string>();

            var progress = GetOrCreate<ProgressManager>(scene, "Progress", changes);
            AddGuide(scene, progress, changes);
            AddPuzzle(scene, progress, changes);

            GetOrCreate<HudController>(scene, "HudController", changes);
            GetOrCreate<JournalController>(scene, "JournalController", changes);
            GetOrCreate<DialogueController>(scene, "DialogueController", changes);
            GetOrCreate<PauseMenuController>(scene, "PauseMenuController", changes);
            GetOrCreate<GameOverController>(scene, "GameOverController", changes);
            GetOrCreate<EndingController>(scene, "EndingController", changes);
            GetOrAdd<PlayerHealth>(player.gameObject, changes);

            AddWorld(scene, changes);
            AddAreas(scene, changes);

            if (changes.Count == 0)
            {
                Debug.Log("[World] Everything is already in the scene. Nothing changed.");
                return;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[World] The gameplay is ready. Save the scene, then press Play. Added: "
                + string.Join(", ", changes) + ".");
        }

        private static void AddGuide(Scene scene, ProgressManager progress, List<string> changes)
        {
            var guide = GetOrCreate<GuideController>(scene, "Guide", changes);
            var ai = FindIn<AIService>(scene);
            if (ai == null) ai = GetOrAdd<AIService>(guide.gameObject, changes);
            FillIfEmpty(guide, "progress", progress, changes);
            FillIfEmpty(guide, "ai", ai, changes);
        }

        private static void AddPuzzle(Scene scene, ProgressManager progress, List<string> changes)
        {
            var puzzle = GetOrCreate<SymbolPuzzleController>(scene, "ShrinePuzzle", changes);
            FillIfEmpty(puzzle, "progress", progress, changes);

            // Also replaces the old test order (sun, moon, star), which has no stones in the scene.
            SerializedProperty order = Field(puzzle, "correctOrder");
            if (order == null) return;
            bool same = order.arraySize == SymbolStones.Order.Count;
            for (int i = 0; same && i < order.arraySize; i++)
                same = order.GetArrayElementAtIndex(i).stringValue == SymbolStones.Order[i];
            if (same) return;
            order.arraySize = SymbolStones.Order.Count;
            for (int i = 0; i < order.arraySize; i++)
                order.GetArrayElementAtIndex(i).stringValue = SymbolStones.Order[i];
            order.serializedObject.ApplyModifiedProperties();
            changes.Add("the order of the symbols");
        }

        private static void AddWorld(Scene scene, List<string> changes)
        {
            GameObject cage = FindModel(scene, "Spirit Cage");
            GameObject stones = FindModel(scene, "Symbol Stones");
            GameObject gate = FindModel(scene, "Ancient Gate");

            var world = GetOrCreate<WorldController>(scene, "Island Gameplay", changes);
            GetOrAdd<AreaTracker>(world.gameObject, changes);
            GetOrAdd<BridgeWalk>(world.gameObject, changes);
            GetOrAdd<TemporaryGuardianKey>(world.gameObject, changes); // TEMPORARY, until Habib's fight is ready.

            FillIfEmpty(world, "spiritCage", cage, changes);
            FillIfEmpty(world, "royalKey", FindModel(scene, "Royal Key"), changes);
            FillIfEmpty(world, "vineBridge", GetOrCreateBridge(scene, changes), changes);
            FillIfEmpty(world, "shrine", FindModel(scene, "Shrine"), changes);
            FillIfEmpty(world, "symbolStones", stones, changes);
            FillIfEmpty(world, "kingsCrest", FindModel(scene, "Kings Crest"), changes);
            FillIfEmpty(world, "ancientGate", gate, changes);

            // Find shows an error for each part that is missing.
            ModelParts.Find(cage, ModelNames.Bird);
            ModelParts.Find(gate, ModelNames.Portal);
            foreach (string part in ModelNames.Symbols.Values) ModelParts.Find(stones, part);
        }

        private static GameObject GetOrCreateBridge(Scene scene, List<string> changes)
        {
            GameObject bridge = FindObject(scene, "Vine Bridge");
            if (bridge != null) return bridge;

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(BridgeModelPath);
            if (model == null)
            {
                Debug.LogError("[World] The model is missing: " + BridgeModelPath);
                return null;
            }
            bridge = (GameObject)PrefabUtility.InstantiatePrefab(model, scene);
            bridge.name = "Vine Bridge";
            bridge.transform.position = BridgePosition;
            bridge.transform.rotation = Quaternion.Euler(0f, BridgeTurn, 0f);
            bridge.transform.localScale *= BridgeScale;
            foreach (Renderer renderer in bridge.GetComponentsInChildren<Renderer>()) UseGalleryMaterials(renderer);
            bridge.SetActive(false);
            Undo.RegisterCreatedObjectUndo(bridge, UndoName);
            changes.Add("Vine Bridge");
            return bridge;
        }

        // The same materials as the other models of the Island scene.
        private static void UseGalleryMaterials(Renderer renderer)
        {
            Material[] materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null) continue;
                string path = MaterialFolder + materials[i].name + ".mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material != null) materials[i] = material;
                else Debug.LogWarning("[World] The material is missing: " + path);
            }
            renderer.sharedMaterials = materials;
        }

        private static void AddAreas(Scene scene, List<string> changes)
        {
            AddArea(scene, "Area Mountain", GameArea.Mountain, 0f, -8f, 9f, changes);
            AddArea(scene, "Area Jungle", GameArea.Jungle, 8f, 8f, 8f, changes);
            AddArea(scene, "Area Shrine", GameArea.Shrine, -13f, 12f, 5f, changes);
            AddArea(scene, "Area Symbol Stones", GameArea.Shrine, -8f, 2f, 5f, changes);
            // There is no cave model yet. Move this one to the place of Habib's guardian.
            AddArea(scene, "Area Cave", GameArea.Cave, 16f, 14f, 5f, changes);
            AddArea(scene, "Area Gate", GameArea.Gate, 0f, 20f, 7f, changes);
        }

        private static void AddArea(Scene scene, string name, GameArea area, float x, float z, float radius,
            List<string> changes)
        {
            if (FindObject(scene, name) != null) return;
            var go = new GameObject(name);
            go.transform.position = new Vector3(x, 0f, z);
            go.AddComponent<AreaZone>().Setup(area, radius);
            Undo.RegisterCreatedObjectUndo(go, UndoName);
            changes.Add(name);
        }

        private static T GetOrCreate<T>(Scene scene, string name, List<string> changes) where T : Component
        {
            var found = FindIn<T>(scene);
            if (found != null) return found;
            var go = new GameObject(name);
            var added = go.AddComponent<T>();
            Undo.RegisterCreatedObjectUndo(go, UndoName);
            changes.Add(typeof(T).Name);
            return added;
        }

        private static T GetOrAdd<T>(GameObject go, List<string> changes) where T : Component
        {
            var found = go.GetComponent<T>();
            if (found != null) return found;
            changes.Add(typeof(T).Name);
            return Undo.AddComponent<T>(go);
        }

        // Keeps a value that somebody already chose.
        private static void FillIfEmpty(Component component, string fieldName, Object value, List<string> changes)
        {
            SerializedProperty field = Field(component, fieldName);
            if (field == null || value == null || field.objectReferenceValue != null) return;
            field.objectReferenceValue = value;
            field.serializedObject.ApplyModifiedProperties();
            changes.Add(component.GetType().Name + "." + fieldName);
        }

        private static SerializedProperty Field(Component component, string fieldName)
        {
            SerializedProperty field = new SerializedObject(component).FindProperty(fieldName);
            if (field == null)
                Debug.LogError("[World] " + component.GetType().Name + " has no field named " + fieldName + ".", component);
            return field;
        }

        private static GameObject FindModel(Scene scene, string name)
        {
            GameObject found = FindObject(scene, name);
            if (found == null)
                Debug.LogError("[World] The object \"" + name + "\" is missing in the Island scene.");
            return found;
        }

        // The two Find methods also find objects that are switched off, so they do not get a copy.

        private static GameObject FindObject(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child.gameObject;
            return null;
        }

        private static T FindIn<T>(Scene scene) where T : Component
        {
            foreach (T found in Object.FindObjectsByType<T>(FindObjectsInactive.Include))
                if (found.gameObject.scene == scene) return found;
            return null;
        }
    }
}
