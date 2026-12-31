using UnityEditor;

namespace LostExplorer.EditorTools
{
    public static class JournalSceneBuilder
    {
        [MenuItem("Screens/Journal/Create Test Scene")]
        public static void CreateTestScene()
        {
            // JournalTester adds the JournalController, the HudController and the PauseMenuController too.
            HudSceneBuilder.CreateWithGuide("Assets/Screens/Journal/Scenes/JournalTest.unity", typeof(JournalTester));
        }
    }
}
