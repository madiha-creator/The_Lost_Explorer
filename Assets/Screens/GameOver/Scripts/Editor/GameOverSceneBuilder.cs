using UnityEditor;

namespace LostExplorer.EditorTools
{
    public static class GameOverSceneBuilder
    {
        [MenuItem("Screens/Game Over/Create Test Scene")]
        public static void CreateTestScene()
        {
            // GameOverTester adds the GameOverController too.
            TestSceneBuilder.Create("Assets/Screens/GameOver/Scenes/GameOverTest.unity",
                typeof(GameOverTester));
        }
    }
}
