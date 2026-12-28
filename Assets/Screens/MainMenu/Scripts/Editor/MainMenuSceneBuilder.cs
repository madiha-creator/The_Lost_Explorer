using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LostExplorer.EditorTools
{
    public static class MainMenuSceneBuilder
    {
        const string ScenePath = "Assets/Screens/MainMenu/Scenes/MainMenu.unity";

        [MenuItem("Screens/Main Menu/Create Main Menu Scene")]
        public static void CreateMainMenuScene()
        {
            Directory.CreateDirectory("Assets/Screens/MainMenu/Scenes");
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.10f, 0.12f, 0.28f, 1f);
            camGo.AddComponent<AudioListener>();

            var menu = new GameObject("MainMenu");
            menu.AddComponent<MainMenuController>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("The Lost Explorer: Main Menu scene created at " + ScenePath);
        }

        [MenuItem("Screens/Main Menu/Open Main Menu Scene")]
        public static void OpenMainMenuScene()
        {
            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            }
            else
            {
                CreateMainMenuScene();
            }
        }
    }
}
