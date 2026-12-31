# HUD Screen

Shown while the player explores the island. It never stops the player or the time. It has not run inside Unity yet.

- Health bar: the player health code calls `SetHealth(current, max)`
- Objective text, from "Read the journal" to "Open the Ancient Gate"
- Royal Key and King's Crest slots, Life and Light icons: dim until the player has them
- Hint panel: H asks the `GuideController`. H does nothing while another screen is open.

Files:

- `Scripts/HudController.cs`: builds the HUD from code. Put one in the game scene.
- `Scripts/HudIcons.cs`: draws the icons
- `Scripts/Objectives.cs`, `HudProgress.cs`, `HealthLogic.cs`, `HintPanelLogic.cs`: the logic, without Unity code. Tested in `Tools/LogicTests`.
- `Scripts/HudTester.cs`: test buttons
- Unity menu: **Screens > HUD > Create Test Scene**

If there is no `ProgressManager` or `GuideController` in the scene, the HUD still opens and writes one message in the Console.

How to test and use it: `Docs/UI_Test_For_Qurat.md`

Keep all HUD files inside this folder.
