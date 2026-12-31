using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LostExplorer.EditorTools
{
    public static class HudSceneBuilder
    {
        const string ScenePath = "Assets/Screens/HUD/Scenes/HudTest.unity";

        [MenuItem("Screens/HUD/Create Test Scene")]
        public static void CreateTestScene()
        {
            // HudTester adds the HudController and the PauseMenuController too.
            TestSceneBuilder.Create(ScenePath,
                typeof(ProgressManager), typeof(AIService), typeof(GuideController), typeof(HudTester));

            // Another or a changed scene means that Create stopped, for example after Cancel.
            var scene = EditorSceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != ScenePath || scene.isDirty) return;

            // The guide has private fields, so fill them like the Inspector does.
            // AIService stays in Fake Mode: no internet.
            var guide = new SerializedObject(Object.FindAnyObjectByType<GuideController>());
            guide.FindProperty("progress").objectReferenceValue = Object.FindAnyObjectByType<ProgressManager>();
            guide.FindProperty("ai").objectReferenceValue = Object.FindAnyObjectByType<AIService>();
            guide.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
