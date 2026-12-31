# UI test for Qurat: Dialogue, Pause, Game Over, Ending, HUD and Journal

These screens have **not run inside Unity yet**. Please do these steps and send Madeha the results.

If something is different from the "You should see" column, send the section and step number, a screenshot, and any red message.

## 1. Get ready

1. Get the `ui-screens` branch and open the project in Unity 6000.6.12f1.
2. Wait until Unity finishes importing.
3. Open **Window > General > Console** and click **Clear**. Switch off **Collapse**.

You should see no red errors. If you see one, stop and send it.

## 2. Test the dialogue box

| # | Do this | You should see |
|---|---|---|
| 1 | In the top menu, click **Screens > Dialogue > Create Test Scene** | The Console says `Test scene created`. The Hierarchy has `Main Camera`, `ProgressManager` and `DialogueTester`. |
| 2 | Set the Game view to **1920x1080** and press **Play** | A dark blue screen with 6 wooden buttons on the right. No dialogue box yet. |
| 3 | Click **bird_freed** | A wooden box with a gold edge at the bottom. The name `Spirit Bird` is above it. The first line starts with `You freed me!`. The Console says `Started: bird_freed`. |
| 4 | Press **Space** | The second line. Only one line changes for each press. |
| 5 | Press **Enter** | The third line |
| 6 | Click anywhere | The fourth line |
| 7 | Click on top of the **ending** button | The fifth line. The button behind the box does not work now. |
| 8 | Press **Space** | The box closes. The Console says `Ended: bird_freed`. |
| 9 | Click **game_over** | The box opens **without a name**. It has 2 lines. |
| 10 | Go to the last line of **game_over**. Close it by clicking on top of the **ending** button | The box closes and no new dialogue opens |
| 11 | Click **ending** and read it to the end | The name `Spirit Bird` and 3 lines |
| 12 | Press **Enter** when no box is open | Nothing happens |
| 13 | Click **All, one after another** and read everything | `bird_freed`, then `game_over`, then `ending`. The box stays open between them. The Console shows `Started` and `Ended` for each one. |
| 14 | Click **Set flag BirdFreed** | The `bird_freed` dialogue opens by itself. Read it to the end. |
| 15 | Click **Set flag BirdFreed** again | Nothing happens. The flag is already set. |
| 16 | Click **Unknown id** | No box. One **red** message: `Unknown conversation id "not_a_real_id". Known ids: bird_freed, game_over, ending.` This red message is correct. |
| 17 | Stop Play. Set the Game view to a small size, for example **1280x720**, and do step 3 again | All the text is inside the box and easy to read |

## 3. Test that the player stops

Do not save the Island scene after this test.

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Island > Open Island Scene** | The Island scene opens |
| 2 | Right-click in the Hierarchy, choose **Create Empty**, then click **Add Component** and add `DialogueTester` | `DialogueController` is added too |
| 3 | Press **Play**. Walk with **W A S D** | The explorer walks normally |
| 4 | Hold **W** and click **bird_freed** | The explorer stops and does not walk on the spot. A short kick is fine, because the click is also the kick button. |
| 5 | Press **W A S D**, **J** and **H** while the box is open | The explorer does not move, kick or react |
| 6 | Press **Space** until the box closes | The explorer does **not** dodge when the box closes |
| 7 | Walk, press **Space**, and click on an empty place | Walking, dodge and kick work again |
| 8 | Click **game_over**. Close it with a mouse click | The explorer does **not** kick when the box closes |
| 9 | Click **All, one after another**. Try to walk between the dialogues | The explorer moves only after the last dialogue closes |
| 10 | Stop Play. Open another scene and choose **Don't Save** | The Island scene is not changed |

## 4. Test the Pause menu

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Pause Menu > Create Test Scene** and press **Play** | `Game time` counts up at the top left. 2 test buttons on the right. |
| 2 | Press **Esc** | A wooden box with the title `Paused` and 4 buttons: Resume, Settings, Restart, Main Menu. `Game time` stops. |
| 3 | Press **Esc** again | The box closes. `Game time` counts again. |
| 4 | Press **Esc**, then click **Resume** | The same as step 3 |
| 5 | Press **Esc**, then click **Settings** | The title `Settings`, 2 sliders and a Back button |
| 6 | Move both sliders. Click **Back**, then **Settings** again | The sliders are where you left them |
| 7 | Press **Esc** in the settings | It goes back to the `Paused` box. `Game time` is still stopped. Press **Esc** again to close it. |
| 8 | Click **Open a dialogue**. Press **Esc** | The pause menu does **not** open. Read the dialogue to the end. |
| 9 | Click **Open an Esc screen**. Press **Esc** one time | The test screen closes. The pause menu does **not** open. |
| 10 | Press **Esc** one more time | Now the pause menu opens |
| 11 | Click **Main Menu** | The main menu opens and moves normally. In its Settings, both sliders have your values, and the music has your volume. |
| 12 | Stop Play. Open the test scene again, press **Play**, press **Esc**, and click **Restart** | The Island scene opens. The explorer can walk, so time is running. |
| 13 | Stop Play. In the Island scene, add an empty object with `PauseMenuController`. Press **Play**, walk, and press **Esc** | The explorer stops. **W A S D**, **J** and **Space** do nothing until you close the menu. Do not save the scene. |

## 5. Test the Game Over screen

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Game Over > Create Test Scene** and press **Play** | 2 test buttons on the right |
| 2 | Click **Show, game listens** | The screen gets dark slowly. A wooden box says `Your journey ends here, but the island's secrets remain.` in gold, and `Perhaps another attempt will lead you home.` under it. |
| 3 | Click on top of the test buttons | Nothing happens. They are behind the screen. |
| 4 | Click **Try Again** | The screen closes. The Console says `Try Again: restart at the cave.` The scene does **not** change. |
| 5 | Click **Show, nobody listens**, then **Try Again** | The Island scene opens and the explorer can walk |
| 6 | Stop Play. Open the test scene again, press **Play**, click **Show, game listens**, then **Main Menu** | The main menu opens |

## 6. Test the Ending

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Ending > Create Test Scene** and press **Play** | 1 test button on the right |
| 2 | Click **Set flag GateOpened** and count | After about 3 seconds the ending opens slowly |
| 3 | Look at the background | A warm orange and purple sky, dark hills, and a sun that rises for about 6 seconds |
| 4 | Read the text | The title `You awakened the island`, 3 lines that start with `You did it!`, then `The Team` with Qurat Ul Ain, Ahamed, Habib, Anila, Ahmed and Madeha |
| 5 | Set the Game view to **1280x720** | All the text is inside the box and easy to read |
| 6 | Click **Main Menu** | The main menu opens |
| 7 | Stop Play. Open the test scene again and add `PauseMenuController` to the `EndingTester` object. Press **Play**, click **Set flag GateOpened**, and press **Esc** at once. Wait 5 seconds. | The ending does **not** open while the pause menu is open |
| 8 | Press **Esc** | The pause menu closes. The ending opens after the rest of the 3 seconds. |
| 9 | Press **Esc** while the ending is open | The pause menu does **not** open |

## 7. Test the HUD

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > HUD > Create Test Scene** and press **Play** | At the top right: a wooden box with `Read the journal`, a full red health bar with `5 / 5`, and 4 **dim** icons: Royal Key, King's Crest, Life, Light. On the left: 13 test buttons. No yellow `[HUD]` message. |
| 2 | Press **H** | A wooden box at the bottom with `Open the old journal and read it. Then follow the pass down the mountain.` It goes away after about 8 seconds. |
| 3 | Click **JournalRead** | The objective is `Free the spirit bird` |
| 4 | Click **BirdFreed** | `Take the power of Life` |
| 5 | Click **HasLife** | The Life icon is green. The objective is `Take the Royal Key`. |
| 6 | Click **HasRoyalKey** | The Royal Key icon is gold. `Open the Shrine and find Light` |
| 7 | Press **H** | `Listening to the island...` for 1 second, then `(Test hint) Look where the light touches the stone.` for about 8 seconds |
| 8 | Click **HasLight** | The Light icon is yellow. `Solve the symbol puzzle` |
| 9 | Click **PuzzleSolved** | `Take the King's Crest` |
| 10 | Click **HasCrest** | The King's Crest icon is gold. `Defeat the Echo Guardian` |
| 11 | Click **GuardianBeaten**, then **GateOpened** | `Open the Ancient Gate`, then `The island is awake` |
| 12 | Click **Reset the game** | `Read the journal`, and all 4 icons are dim again |
| 13 | Click **HUD off / on**. Click **HasLife** and **HasRoyalKey**. Click **HUD off / on** again | The HUD goes away. When it comes back, Life and Royal Key are already bright. |
| 14 | Click **Health -1** three times, then **Health +1** | The red bar gets shorter: `4 / 5`, `3 / 5`, `2 / 5`. Then `3 / 5`. |
| 15 | Press **Esc**, then **H** | The pause menu opens. **H** does nothing while it is open. |
| 16 | Close the pause menu. Press **H**, press **Esc** while the hint is there, wait 10 seconds, and press **Esc** again | The hint is still there after the pause, and then it goes away |
| 17 | Stop Play. Delete `GuideController` from the Hierarchy, press **Play**, and press **H** | The HUD opens. There is **one** yellow message that says `GuideController` was not found. **H** does nothing. Do not save the scene. |

Now test it with the player. Do not save the Island scene after this test.

| # | Do this | You should see |
|---|---|---|
| 1 | Open the Island scene, add an empty object with `HudController`, and press **Play** | The HUD opens. There is **one** yellow message that says `ProgressManager` and `GuideController` were not found. |
| 2 | Look at the top left | The old dark text panel from the player script is still there. It also shows an objective. **This is expected.** The two boxes do not touch. |
| 3 | Walk, run, kick and dodge | Everything works. The HUD never stops the player. |
| 4 | Press **H** | After your J and H change is merged: **no** hit reaction. H must only ask for a hint. Before that, the explorer still plays a hit reaction, and this is expected. |

## 8. Test the Journal

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Journal > Create Test Scene** and press **Play** | The HUD at the top right with `Read the journal`. 10 test buttons on the left. |
| 2 | Press **J** | A tall wooden page: `Mountain: The Awakening`, the first story text, and `1 / 2`. There are **Close** and **Next** buttons, but no **Back**. The HUD objective is now `Free the spirit bird`. |
| 3 | Click **Next** | `Jungle: The Spirit Bird` with one part, and `2 / 2`. Now there is **Back**, but no **Next**. |
| 4 | Click **Back**, then **Next**, then **Close** | The pages change, and then the journal closes |
| 5 | Press **J** two times | The journal opens at the Jungle page and closes again |
| 6 | Press **J**, then **Esc** one time | The journal closes. The pause menu does **not** open. |
| 7 | Press **Esc**, then **J** | The pause menu opens. **J** does nothing. Press **Esc** to close the pause menu. |
| 8 | Click **BirdFreed** and press **J** | The Jungle page has a second part about the power of Life. Close the journal after each step. |
| 9 | Click **HasRoyalKey** and press **J** | The Jungle page has a third part about the key. A new page `Shrine: The King's Clue`, and `/ 3`. |
| 10 | Click **PuzzleSolved** and press **H** at once | A gold message in the upper middle: `The stones are shining. The King's Crest is mine.` It goes away after about 5 seconds. The hint box at the bottom and the HUD box are **not** covered. |
| 11 | Click **HasCrest** and press **J** | A new page `Cave: The Echo Guardian`, and `/ 4` |
| 12 | Click **GuardianBeaten** and press **J** | A new page `Ancient Gate: The Final Passage` with one part, and `/ 5` |
| 13 | Click **GateOpened** and press **J** | The Gate page has a second part about the sunrise |
| 14 | Read all 5 pages | All the text is inside the page. No page needs to scroll with the normal text. |
| 15 | Keep the journal open. In the Hierarchy, open **JournalCanvas > Book > Page > View**, select **Text**, and set **Font Size** to `70`. Click on the Game view. | A gold bar appears on the right. The mouse wheel, dragging the text, and dragging the bar all scroll. The text never goes over the title or the buttons. |
| 16 | Click **Next** or **Back** after you scroll down | The new page starts at the top |
| 17 | Close the journal, click **Reset the game**, and press **J** | Only 2 pages again |
| 18 | Stop Play. Delete `ProgressManager` and `GuideController` from the Hierarchy, press **Play**, and press **J** | The journal still opens, with 2 pages. The Console has one yellow `[Journal]` message and one yellow `[HUD]` message. Do not save the scene. |

**J and H in the game.** After your J and H change is merged to `main` and this branch has it, do this test in the Island scene. Add an empty object with `JournalController` and `HudController`, and do not save the scene.

| # | Do this | You should see |
|---|---|---|
| 1 | Press **J** | **J must only open the journal.** The explorer does not kick. |
| 2 | Press **W A S D** and **Space** while the journal is open | The explorer does not move or dodge |
| 3 | Close the journal and press **H** | **H must only ask for a hint.** The explorer has no hit reaction. |
| 4 | Click on an empty place, then press **Space** | The kick and the dodge still work |

Before your change is merged, J also kicks and H also plays a hit reaction.

## 9. Use the screens in the game

Add an empty object to the Island scene with `HudController`, `JournalController`, `DialogueController`, `PauseMenuController`, `GameOverController` and `EndingController`. The scene also needs a `ProgressManager`, and a `GuideController` with its fields filled (see `Docs/Unity_Setup_For_Ahamed.md`). Then the objective, the icons, the hints, the journal, the bird dialogue, the pause menu and the ending work by themselves.

The health bar needs a call each time the health changes, and one at the start:

```csharp
[SerializeField] private HudController hud;

hud.SetHealth(currentHealth, maxHealth);
```

Game Over needs one call, `gameOver.Show();`, when the player has no health left. To restart at the cave, listen to `TryAgain`:

```csharp
[SerializeField] private GameOverController gameOver;

private void OnEnable() { gameOver.TryAgain += RestartAtCave; }
private void OnDisable() { gameOver.TryAgain -= RestartAtCave; }
```

For the dialogue:

```csharp
[SerializeField] private DialogueController dialogue;

private void OnEnable() { dialogue.DialogueEnded += OnDialogueEnded; }
private void OnDisable() { dialogue.DialogueEnded -= OnDialogueEnded; }

private void OnDialogueEnded(string id)
{
    if (id == "ending") { /* go to the next screen */ }
}
```

| When | Call |
|---|---|
| Show a saved conversation | `dialogue.ShowById("ending");` |
| Show your own text | `dialogue.Show("Spirit Bird", new[] { "Hello!", "Follow me." });` |
| Your own screen opens | `UiLock.Open(this);` |
| Your own screen closes, and in `OnDisable` | `UiLock.Close(this);` |
| Before a key opens your screen | `if (UiLock.IsBusy) return;` |
