using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LostExplorer.EditorTools
{
    /// <summary>Makes the test scenes of the screens: a camera and one object for each script.</summary>
    public static class TestSceneBuilder
    {
        public static void Create(string scenePath, params Type[] scripts)
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Screens] Stop Play mode first, then create the scene.");
                return;
            }
            // Asks to save the open scene. Cancel stops here.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(Path.GetDirectoryName(scenePath));
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.10f, 0.12f, 0.28f, 1f);
            camGo.AddComponent<AudioListener>();

            foreach (Type script in scripts) new GameObject(script.Name).AddComponent(script);

            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.Refresh();
            Debug.Log("[Screens] Test scene created: " + scenePath);
        }
    }
}
