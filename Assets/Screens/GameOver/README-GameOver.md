# Game Over Screen

Shown when the explorer's health reaches zero. It has not run inside Unity yet.

- `Scripts/GameOverController.cs`: builds the screen from code. Put one in the game scene and call `Show()`.
- `Scripts/GameOverLogic.cs`: the logic, without Unity code. Tested in `Tools/LogicTests`.
- `Scripts/GameOverTester.cs`: test buttons
- Unity menu: **Screens > Game Over > Create Test Scene**

The text is `game_over` in `Assets/Screens/Dialogue/Resources/dialogue_lines.json`. **Try Again** sends the `TryAgain` event, so the game can restart at the cave. If nobody listens, Island loads again.

How to test and use it: `Docs/UI_Test_For_Qurat.md`

Keep all files of this screen inside this folder.
