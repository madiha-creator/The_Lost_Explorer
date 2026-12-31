using UnityEditor;

namespace LostExplorer.EditorTools
{
    public static class DialogueSceneBuilder
    {
        [MenuItem("Screens/Dialogue/Create Test Scene")]
        public static void CreateTestScene()
        {
            // DialogueTester adds the DialogueController too.
            TestSceneBuilder.Create("Assets/Screens/Dialogue/Scenes/DialogueTest.unity",
                typeof(ProgressManager), typeof(DialogueTester));
        }
    }
}
