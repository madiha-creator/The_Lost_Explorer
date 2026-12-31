using UnityEditor;

namespace LostExplorer.EditorTools
{
    public static class PauseSceneBuilder
    {
        [MenuItem("Screens/Pause Menu/Create Test Scene")]
        public static void CreateTestScene()
        {
            // PauseTester adds the PauseMenuController and a DialogueController too.
            TestSceneBuilder.Create("Assets/Screens/PauseMenu/Scenes/PauseTest.unity",
                typeof(PauseTester));
        }
    }
}
