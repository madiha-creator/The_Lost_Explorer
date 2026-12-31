using UnityEditor;

namespace LostExplorer.EditorTools
{
    public static class EndingSceneBuilder
    {
        [MenuItem("Screens/Ending/Create Test Scene")]
        public static void CreateTestScene()
        {
            // EndingTester adds the EndingController too.
            TestSceneBuilder.Create("Assets/Screens/Ending/Scenes/EndingTest.unity",
                typeof(ProgressManager), typeof(EndingTester));
        }
    }
}
