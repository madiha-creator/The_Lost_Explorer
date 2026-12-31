using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LostExplorer.EditorTools
{
    public static class DialogueSceneBuilder
    {
        const string ScenePath = "Assets/Screens/Dialogue/Scenes/DialogueTest.unity";

        [MenuItem("Screens/Dialogue/Create Test Scene")]
        public static void CreateTestScene()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Dialogue] Stop Play mode first, then create the scene.");
                return;
            }
            // Asks to save the open scene. Cancel stops here.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory("Assets/Screens/Dialogue/Scenes");
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.10f, 0.12f, 0.28f, 1f);
            camGo.AddComponent<AudioListener>();

            new GameObject("Progress").AddComponent<ProgressManager>();

            // DialogueTester adds the DialogueController too.
            new GameObject("Dialogue").AddComponent<DialogueTester>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("[Dialogue] Test scene created: " + ScenePath);
        }
    }
}
