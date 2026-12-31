using System;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace LostExplorer.EditorTools
{
    public static class HudSceneBuilder
    {
        [MenuItem("Screens/HUD/Create Test Scene")]
        public static void CreateTestScene()
        {
            // HudTester adds the HudController and the PauseMenuController too.
            CreateWithGuide("Assets/Screens/HUD/Scenes/HudTest.unity", typeof(HudTester));
        }

        /// <summary>A test scene with a tester, a ProgressManager, and a guide that is ready for the H key.</summary>
        public static void CreateWithGuide(string scenePath, Type tester)
        {
            TestSceneBuilder.Create(scenePath,
                typeof(ProgressManager), typeof(AIService), typeof(GuideController), tester);

            // Another or a changed scene means that Create stopped, for example after Cancel.
            var scene = EditorSceneManager.GetActiveScene();
            if (EditorApplication.isPlaying || scene.path != scenePath || scene.isDirty) return;

            // The guide has private fields, so fill them like the Inspector does.
            // AIService stays in Fake Mode: no internet.
            var guide = new SerializedObject(UnityEngine.Object.FindAnyObjectByType<GuideController>());
            guide.FindProperty("progress").objectReferenceValue = UnityEngine.Object.FindAnyObjectByType<ProgressManager>();
            guide.FindProperty("ai").objectReferenceValue = UnityEngine.Object.FindAnyObjectByType<AIService>();
            guide.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
