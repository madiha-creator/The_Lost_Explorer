# Pause Menu Screen

Opens and closes with Esc during gameplay. Game time stops while it is open. It has not run inside Unity yet.

- `Scripts/PauseMenuController.cs`: builds the menu and the settings from code. Put one in the game scene.
- `Scripts/PauseLogic.cs`: the logic, without Unity code. Tested in `Tools/LogicTests`.
- `Scripts/VolumeKeys.cs`: the same PlayerPrefs keys as the main menu
- `Scripts/PauseTester.cs`: test buttons
- Unity menu: **Screens > Pause Menu > Create Test Scene**

Esc does not open it while another screen is open, or in the frame in which another screen closes. In the settings, Esc goes back to the menu.

How to test and use it: `Docs/UI_Test_For_Qurat.md`

Keep all files of this screen inside this folder.
