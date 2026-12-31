# Ending Screen

Opens about 3 seconds after `GameFlag.GateOpened` is set. If another screen is open then, it waits. It has not run inside Unity yet.

- `Scripts/EndingController.cs`: builds the screen from code. Put one in the game scene.
- `Scripts/SunrisePicture.cs`: draws the sky, the sun and the hills
- `Scripts/EndingText.cs`: the title and the team names
- `Scripts/EndingTimer.cs`: the logic, without Unity code. Tested in `Tools/LogicTests`.
- `Scripts/EndingTester.cs`: test button
- Unity menu: **Screens > Ending > Create Test Scene**

The other lines are `ending` in `Assets/Screens/Dialogue/Resources/dialogue_lines.json`.

How to test and use it: `Docs/UI_Test_For_Qurat.md`

Keep all files of this screen inside this folder.
