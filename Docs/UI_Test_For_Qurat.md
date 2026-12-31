# UI test for Qurat: Dialogue screen

This screen has **not run inside Unity yet**. Please do these steps and send Madeha the results.

If something is different from the "You should see" column, send the step number, a screenshot, and any red message.

## 1. Get ready

1. Get the `ui-screens` branch and open the project in Unity 6000.6.12f1.
2. Wait until Unity finishes importing.
3. Open **Window > General > Console** and click **Clear**. Switch off **Collapse**.

You should see no red errors. If you see one, stop and send it.

## 2. Test the dialogue box

| # | Do this | You should see |
|---|---|---|
| 1 | In the top menu, click **Screens > Dialogue > Create Test Scene** | The Console says `Test scene created`. The Hierarchy has `Main Camera`, `Progress` and `Dialogue`. |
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
| 7 | Walk, press **Space**, and press **J** | Walking, dodge and kick work again |
| 8 | Click **game_over**. Close it with a mouse click | The explorer does **not** kick when the box closes |
| 9 | Click **All, one after another**. Try to walk between the dialogues | The explorer moves only after the last dialogue closes |
| 10 | Stop Play. Open another scene and choose **Don't Save** | The Island scene is not changed |

## 4. Use it in the game

Add an empty object with `DialogueController` to the scene. If the scene has a `ProgressManager`, the bird dialogue then works by itself.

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
