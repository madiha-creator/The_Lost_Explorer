using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace LostExplorer.LoadingScreen.Editor
{
    public static class LoadingSceneBuilder
    {
        private const string ScenePath = "Assets/Screens/Loading/Scenes/Loading.unity";

        [MenuItem("Screens/Loading/Create Loading Scene")]
        public static void CreateLoadingScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.07f, 0.16f, 1f);

            var lightGo = new GameObject("Directional Light", typeof(Light));
            var light = lightGo.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            new GameObject("EventSystem", typeof(EventSystem),
                typeof(InputSystemUIInputModule));

            new GameObject("LoadingController", typeof(LoadingController));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("[Loading] Scene created at " + ScenePath);
        }

        [MenuItem("Screens/Loading/Open Loading Scene")]
        public static void OpenLoadingScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }
    }
}
