using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LostExplorer.EditorTools
{
    /// <summary>
    /// Menu: Screens > Island > Add Awakening. It adds one object "Island Awakening" to the open Island scene
    /// and fills its fields. Running it again fills the fields again and makes no copy. Ctrl+Z takes it back.
    /// </summary>
    public static class IslandAwakeningMenu
    {
        private const string IslandPath = "Assets/Screens/Island/Scenes/Island.unity";
        private const string MaterialFolder = "Assets/Screens/RealisticTest/MaterialsGallery/";
        private const string ShaderPath = "Assets/Scripts/World/AwakeningGround.shader";
        private const string ObjectName = "Island Awakening";
        private const string UndoName = "Add Awakening";

        [MenuItem("Screens/Island/Add Awakening")]
        public static void AddAwakening()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Awakening] Stop Play mode first.");
                return;
            }
            Scene scene = SceneManager.GetActiveScene();
            if (scene.path != IslandPath)
            {
                Debug.LogError("[Awakening] Click Screens > Island > Open Island Scene first.");
                return;
            }
            var progress = FindIn<ProgressManager>(scene);
            if (progress == null)
            {
                Debug.LogError("[Awakening] Click Screens > Island > Add Gameplay first.");
                return;
            }
            Transform cage = FindModel(scene, "Spirit Cage");
            Transform stones = FindModel(scene, "Symbol Stones");
            Transform gate = FindModel(scene, "Ancient Gate");
            if (cage == null || stones == null || gate == null) return; // The missing object has its own error.

            Undo.IncrementCurrentGroup();
            Undo.SetCurrentGroupName(UndoName);
            int undoGroup = Undo.GetCurrentGroup();

            var awakening = FindIn<IslandAwakening>(scene);
            bool isNew = awakening == null;
            if (isNew)
            {
                var go = new GameObject(ObjectName);
                Undo.RegisterCreatedObjectUndo(go, UndoName);
                awakening = Undo.AddComponent<IslandAwakening>(go);
            }

            var missing = new List<string>();
            var fields = new SerializedObject(awakening);
            Fill(fields, "progress", progress, missing);
            Fill(fields, "spiritCage", cage, missing);
            Fill(fields, "symbolStones", stones, missing);
            Fill(fields, "ancientGate", gate, missing);
            Fill(fields, "sun", FindSun(scene), missing);
            Fill(fields, "view", FindCamera(scene), missing);
            Fill(fields, "groundShader", AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath), missing);
            FillMaterials(fields, missing);
            bool changed = fields.ApplyModifiedProperties();
            Undo.CollapseUndoOperations(undoGroup);

            if (missing.Count > 0)
                Debug.LogWarning("[Awakening] Missing: " + string.Join(", ", missing)
                    + ". The rest works without it.", awakening);
            if (!isNew && !changed)
            {
                Debug.Log("[Awakening] Everything is already in the scene. Nothing changed.", awakening);
                return;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("[Awakening] The island can wake up now. Save the scene, then press Play.", awakening);
        }

        private static void FillMaterials(SerializedObject fields, List<string> missing)
        {
            var found = new List<Material>();
            foreach (string name in AwakeningMaterials.Names)
            {
                string file = name + AwakeningMaterials.AsleepEnd + ".mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + file);
                if (material != null) found.Add(material);
                else missing.Add(file);
            }
            SerializedProperty list = fields.FindProperty("asleepMaterials");
            list.arraySize = found.Count;
            for (int i = 0; i < found.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = found[i];
        }

        private static void Fill(SerializedObject fields, string name, Object value, List<string> missing)
        {
            if (value != null) fields.FindProperty(name).objectReferenceValue = value;
            else missing.Add(name);
        }

        private static Light FindSun(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Light light in root.GetComponentsInChildren<Light>(true))
                if (light.type == LightType.Directional) return light;
            return null;
        }

        private static Camera FindCamera(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Camera camera in root.GetComponentsInChildren<Camera>(true))
                if (camera.CompareTag("MainCamera")) return camera;
            return null;
        }

        private static Transform FindModel(Scene scene, string name)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == name) return root.transform;
            Debug.LogError("[Awakening] The object \"" + name + "\" is missing in the Island scene.");
            return null;
        }

        // Also finds an object that is switched off, so it does not get a copy.
        private static T FindIn<T>(Scene scene) where T : Component
        {
            foreach (T found in Object.FindObjectsByType<T>(FindObjectsInactive.Include))
                if (found.gameObject.scene == scene) return found;
            return null;
        }
    }
}
