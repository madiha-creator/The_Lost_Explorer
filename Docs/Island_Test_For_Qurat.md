# Island gameplay test for Qurat

The island gameplay has **not run inside Unity yet**. Please do these steps and send Madeha the results.

If something is different from the "You should see" column, send the section and step number, a screenshot, and any red message.

## 1. Get ready

1. Get the `island-gameplay` branch and open the project in Unity 6000.6.12f1.
2. Wait until Unity finishes importing.
3. Open **Window > General > Console** and click **Clear**. Switch off **Collapse**.

You should see no red errors. If you see one, stop and send it.

## 2. Add the gameplay to the Island scene

Do **not** click **Create Island Scene**. It makes the scene again, and the animations are lost.

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Island > Open Island Scene**, then **Screens > Island > Add Gameplay** | The Console says `The gameplay is ready` and lists what it added. No red message. |
| 2 | Look at the Hierarchy | New objects: `Progress`, `Guide`, `ShrinePuzzle`, six objects with the names of the screen controllers, `Island Gameplay`, `Vine Bridge` (gray, because it is hidden), and six objects that start with `Area`. **Player** has a `PlayerHealth` component. |
| 3 | Select `Guide`, then `ShrinePuzzle` | The **Progress** and **Ai** fields are filled. **Correct Order** is `moon`, `mountain`, `leaf`, `sun`. |
| 4 | Click **Screens > Island > Add Gameplay** again | `Everything is already in the scene. Nothing changed.` There are no copies. |
| 5 | Save the scene with **Ctrl + S** and press **Play**. Walk, run, kick and dodge. | The animations work as before. The HUD is at the top right. No red message. |

## 3. Play the full game

Start from a new **Play**. The game needs this order.

| # | Do this | You should see |
|---|---|---|
| 1 | Look at the island before you walk | The bird is in the Spirit Cage. You do **not** see the Royal Key, the vine bridge, the Kings Crest, or the light inside the Ancient Gate. |
| 2 | Press **J**, then close the journal | The HUD objective is `Free the spirit bird` |
| 3 | Walk to the Spirit Cage (in front of you, on the right) | A small wooden box at the bottom: `Press E to free the spirit bird`. It goes away when you walk away. |
| 4 | Press **E** near the cage | The bird goes away. The bird dialogue opens. The small box is hidden while the dialogue is open. |
| 5 | Read the dialogue to the end | The Royal Key model is on the ground near the cage. **Life** and **Royal Key** are bright in the HUD. The objective is `Open the Shrine and find Light`. |
| 6 | Walk to the left, in the direction of the Shrine, until you see the text | `Press E to grow the vine bridge` |
| 7 | Press **E** | `The vine bridge is growing...` The bridge grows in about 2 seconds. Its materials look right, and nothing is pink. |
| 8 | Walk over the bridge from one end to the other | The explorer walks **on** the planks, up and down again, and does not jump or shake |
| 9 | Walk to the Shrine and press **E** | First `Press E to open the Shrine`. Then **Light** is bright, and the objective is `Solve the symbol puzzle`. |
| 10 | Walk to the Symbol Stones. Walk slowly from one stone to the next. | The text changes: `Press E to touch the moon stone`, `mountain`, `leaf`, `sun`. The name is the same as the picture on the stone next to you. |
| 11 | Press **E** at **moon**, then at **sun** | `Correct: 1 of 4`, then `Wrong stone. Start again from the first one.` |
| 12 | Press **E** at **moon**, **mountain**, **leaf**, **sun** | `Correct: 1 of 4`, `2 of 4`, `3 of 4`. Then the gold journal message about the stones, the Kings Crest model appears, and **King's Crest** is bright. |
| 13 | Walk away from all objects | `(TEST) Press G to beat the Echo Guardian`. This is **temporary**, until Habib's fight is ready. |
| 14 | Press **G** | `(TEST) The Echo Guardian is beaten`. The objective is `Open the Ancient Gate`. |
| 15 | Walk to the Ancient Gate and press **E** | First `Press E to open the Ancient Gate`. Then the light inside the gate appears. |
| 16 | Wait about 3 seconds | The ending opens with the sunrise |

## 4. Try the wrong order

Stop Play and press **Play** again. Nothing must open in these steps.

| # | Do this | You should see |
|---|---|---|
| 1 | Walk to the Ancient Gate and press **E** | `The Ancient Gate is locked. Missing: the King's Crest, the power of Life, the power of Light, a win against the Echo Guardian.` All the text is inside the box. |
| 2 | Walk to the Symbol Stones and press **E** | `The symbol stones are locked. Missing: the power of Light.` |
| 3 | Walk to the Shrine and press **E** | `The Shrine is locked. Missing: the Royal Key, the vine bridge.` |
| 4 | Walk between the Shrine and the Spirit Cage until you see a text, and press **E** | `The vine bridge cannot grow yet. Missing: the power of Life.` |
| 5 | Press **G** | `(TEST) G does not work yet. Missing: the King's Crest.` |
| 6 | Walk to the Spirit Cage. Press **Esc**, then **E**. Press **Esc** again. | The text is hidden while the pause menu is open, and **E** does nothing. The bird is still in the cage. |
| 7 | Press **J**, then **E**. Close the journal. | The same as step 6 |
| 8 | Free the bird. Do **not** grow the bridge. Walk around it to the Shrine and press **E**. | `The Shrine is locked. Missing: the vine bridge.` |

## 5. Test the areas

Stop Play and press **Play** again. Do **not** free the bird. Then each hint is a saved hint, and it shows in which area you are. Press **H** in each place.

| # | Do this | You should see |
|---|---|---|
| 1 | Press **H** at the start | A hint that starts with `Open the old journal` |
| 2 | Press **H** next to the Spirit Cage | `Something small is calling for help nearby.` |
| 3 | Press **H** next to the Shrine, and next to the Symbol Stones | `The Royal Key opens the Shrine.` |
| 4 | Press **H** in front of the Ancient Gate | `The Ancient Gate remains closed.` |
| 5 | Press **H** in front of the waterfall, on the right at the back | `The Echo Guardian learns from your repeated moves.` |

There is no cave in the scene yet, so **Area Cave** is at the waterfall for now. When Habib's guardian has a place, move `Area Cave` there. To change an area, move its object or change **Radius**. A yellow circle shows the size when the object is selected.

## 6. Test a missing model

**Do not save the scene after this test.**

| # | Do this | You should see |
|---|---|---|
| 1 | Stop Play. Delete **Kings Crest** from the Hierarchy and press **Play**. | One red message: `The object "Kings Crest" is missing.` This red message is correct. The rest of the game still works. |
| 2 | Stop Play. Open another scene and choose **Don't Save**. | The Island scene still has the Kings Crest |

## 7. After the test

- If sections 2 to 5 are right, commit `Island.unity` on the `island-gameplay` branch. Without it, the gameplay is not in the scene for the rest of the team.
- **Before the demo:** select `Guide` and switch **Fake Mode** off, or the guide only shows a test hint.
- **When Habib's fight is ready:** the steps to remove the **G** key are at the top of `Assets/Scripts/World/TemporaryGuardianKey.cs`.
