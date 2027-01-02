# Player health test for Qurat

The player health has **not run inside Unity yet**. Please do these steps and send Madeha the results.

If something is different from the "You should see" column, send the section and step number, a screenshot, and any red message.

## 1. Get ready

1. Get the `player-health` branch and open the project in Unity 6000.6.12f1.
2. Wait until Unity finishes importing.
3. Open **Window > General > Console** and click **Clear**. Switch off **Collapse**.

You should see no red errors. If you see one, stop and send it.

## 2. Test the health rules

This scene has no explorer and no guardian. It tests the numbers and the Game Over screen.

| # | Do this | You should see |
|---|---|---|
| 1 | In the top menu, click **Screens > Player Health > Create Test Scene** | The Console says `Test scene created`. The Hierarchy has `Main Camera`, `PlayerHealth`, `HudController`, `GameOverController` and `PlayerHealthTester`. |
| 2 | Press **Play** | The HUD at the top right with a full red bar and `5 / 5`. On the left: **Hit 1**, **Hit 5** and **Reset**. One yellow `[HUD]` message about `ProgressManager` and `GuideController`. It is expected. No red message. |
| 3 | Click **Hit 1** | `4 / 5`, and the red bar is shorter |
| 4 | Wait 2 seconds. Click **Hit 1** two times, very fast | `3 / 5`. The second click does nothing, because the player is safe for 1 second after a hit. |
| 5 | Wait 2 seconds. Click **Hit 1** | `2 / 5` |
| 6 | Click **Reset** | `5 / 5` |
| 7 | Put the mouse on **Hit 1**. Press **Space** and click **at once** | Still `5 / 5`. The dodge protects for half a second. |
| 8 | Press **Space**, wait 2 seconds, and click **Hit 1** | `4 / 5`. The dodge is over. |
| 9 | Wait 2 seconds. Press **Space**, press it again a little more than half a second later, and click **Hit 1** at once | `3 / 5`. The second dodge came too early, so it does not protect. The timing is difficult. Try it a few times. |
| 10 | Click **Reset**, then **Hit 5** | `0 / 5`. The Game Over screen opens slowly. |
| 11 | Click where the test buttons are | Nothing happens. They are behind the screen. |
| 12 | Click **Try Again** | The Game Over screen closes. `5 / 5`. The scene does **not** change. |
| 13 | Click **Hit 5** | `0 / 5`, and the Game Over screen opens again |
| 14 | Stop Play. Delete `HudController` and `GameOverController` from the Hierarchy, press **Play**, and click **Hit 5** | One red message: `The player has no health left, but this scene has no GameOverController.` This red message is correct. Do not save the scene. |

## 3. Add the health to the Island scene

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Island > Open Island Scene**, then **Screens > Island > Add Player Health** | The Console says `The player health is ready.` **Player** has a `PlayerHealth` component. The Hierarchy has one `HudController` and one `GameOverController`. The rest of the scene is the same. |
| 2 | Click **Screens > Island > Add Player Health** again | `Everything is already in the scene. Nothing changed.` There are no copies. |
| 3 | Save the scene with **Ctrl + S** and press **Play** | `5 / 5` at the top right, and no red message. There is no guardian yet, and this is fine. |
| 4 | Walk, run, kick (**K** or left click) and dodge (**Space**) | Everything works as before |
| 5 | Press **H** | The explorer does nothing, and the health stays `5 / 5`. H only asks for a hint. |

## 4. Test with a guardian

This test uses a capsule as the guardian. If `Echo Guardian` is already in the scene, skip this section and do section 5 of `Docs/Island_Test_For_Qurat.md`.

Stop Play first. **Do not save the Island scene after this test.**

| # | Do this | You should see |
|---|---|---|
| 1 | Click **GameObject > 3D Object > Capsule**. Set its **Position** to `0, 1, 2`. Remove its **Capsule Collider**. Add the component `GuardianController`. | Unity also adds `CharacterController` and `GuardianHealth` |
| 2 | Drag **Player** from the Hierarchy into the **Player** field of `GuardianController`. Leave **On Hit Player** empty. | The field shows `Player`. The health script connects to the guardian by itself. |
| 3 | Press **Play** and stand still | The capsule comes to the player. After each attack the explorer plays the **hit animation** and the health goes down by 1. |
| 4 | Stand still until the health is `0 / 5` | The Game Over screen opens **one** time |
| 5 | Click **Try Again** | `5 / 5`. The player and the guardian stay where they are, so the guardian attacks again. **This is expected for now.** |
| 6 | Press **Space** many times while the guardian attacks | Some attacks do nothing, but not all of them. A dodge protects for half a second, and again only 1 second after the last one that protected. |
| 7 | Stop Play. Add an empty object with `JournalController`. Press **Play**, wait for the guardian, and press **J** | The journal opens. The health does **not** change while it is open, also when you wait 10 seconds. |
| 8 | Close the journal | The guardian can hurt the player again |
| 9 | Stop Play. Open another scene and choose **Don't Save** | The Island scene has the health, but no capsule and no journal |

## 5. Use it in the game

- The real guardian needs no setup for the health. `PlayerHealth` finds every `GuardianController` that is in the scene at the start, also one that is switched off. It does not find a guardian that code creates later.
- Other dangers can call `TakeDamage(1)` on `PlayerHealth`. `ResetHealth()` gives full health again.
- **Try Again:** `PlayerHealth` fills the health. `GuardianFight` listens to `TryAgain` too: it resets the guardian and moves the player away from it. The scene stays open.
