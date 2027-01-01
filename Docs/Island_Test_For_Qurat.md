# Island gameplay and guardian test for Qurat

The island gameplay and the guardian fight have **not run inside Unity yet**. Please do these steps and send Madeha the results.

If something is different from the "You should see" column, send the section and step number, a screenshot, and any red message.

**The keys:** WASD move, Shift run, K or left click kick, Space dodge, E interact, J journal, H hint, Esc pause.

## 1. Get ready

1. Get the `guardian-fight` branch and open the project in Unity 6000.6.12f1.
2. Wait until Unity finishes importing.
3. Open **Window > General > Console** and click **Clear**. Switch off **Collapse**.

You should see no red errors. If you see one, stop and send it.

## 2. Set up the Island scene

Do **not** click **Create Island Scene**. It makes the scene again, and the animations are lost.

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Island > Open Island Scene**, then **Screens > Island > Add Gameplay** | The Console says `The gameplay is ready` and lists what it added. No red message. If you did this before, it can say `Everything is already in the scene`. |
| 2 | Look at the Hierarchy | `Progress`, `Guide`, `ShrinePuzzle`, six objects with the names of the screen controllers, `Island Gameplay`, `Vine Bridge` (gray, because it is hidden), and six objects that start with `Area`. **Player** has a `PlayerHealth` component. |
| 3 | Select `Guide`, then `ShrinePuzzle` | The **Progress** and **Ai** fields are filled. **Correct Order** is `moon`, `mountain`, `leaf`, `sun`. |
| 4 | Select `Island Gameplay` and look at the Inspector | There is no component with the name **Missing (Mono Script)**. If there is one, it is the old **G** test key: click its three dots and choose **Remove Component**. |
| 5 | Select `Area Cave` | **Position** is `0, 0, 14`. If you see `16, 0, 14`, it is from an older test. Change it to `0, 0, 14`. |
| 6 | Click **Screens > Island > Add Guardian** | The Console says `[Guardian] Added.` The Hierarchy has `Echo Guardian`, `Guardian Point A` and `Guardian Point B`. The guardian stands in front of the Ancient Gate and looks at the player, not at the gate. Its feet are on the ground. |
| 7 | Click **Tools > Lost Explorer > Set Up Guardian Animations** | The Console says `8 animations are ready` and `The guardian is connected`. No red message. |
| 8 | Click **Add Gameplay** again, then **Add Guardian** again | `Everything is already in the scene. Nothing changed.` and `The guardian is already in the scene.` There are no copies. |
| 9 | Save the scene with **Ctrl + S** and press **Play** | No red message. The HUD is at the top right. The dark panel at the top left shows all the keys, and all the text is inside the panel. |

## 3. Test the keys and the guardian before the Crest

Start from a new **Play**. Do not free the bird yet.

| # | Do this | You should see |
|---|---|---|
| 1 | Walk with **W A S D** and hold **Shift** | The explorer walks and runs |
| 2 | Press **K** one time | One kick. The Console says `[Island] Kick` one time. |
| 3 | Click the left mouse button one time | The same as step 2 |
| 4 | Press **J** | Only the journal opens. The explorer does **not** kick, and there is no new `[Island] Kick`. |
| 5 | Press **K** and click on an empty place while the journal is open. Then close the journal. | No kick, also not after the journal closes |
| 6 | Press **Space** | One dodge |
| 7 | Press **Esc** and press **K**. Close the pause menu. | No kick |
| 8 | Walk to the Echo Guardian and stand next to it for 10 seconds | It breathes slowly, but it does not walk, turn or attack. The health stays `5 / 5`. |
| 9 | Kick it 12 times | Nothing happens to it. It does not block, and it does not fall. |

## 4. Play until the King's Crest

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

Do not stop Play. Go on with section 5.

## 5. The guardian fight

The guardian has 10 health. It attacks when you are near. An attack lands about half a second after it starts.

| # | Do this | You should see |
|---|---|---|
| 1 | Walk from the stones in the direction of the Ancient Gate and watch the guardian | Now it walks with heavy steps, and it comes to you when you are near. It looks in the direction in which it walks. It does **not** walk backwards. |
| 2 | Stand still next to it for one attack | The explorer plays the hit animation, and the health goes from `5 / 5` to `4 / 5` |
| 3 | Press **Space** just before the next attack lands | The health does not change. A dodge protects for half a second, and again only after 1 second. |
| 4 | Watch its attacks. Dodge or step back, so you do not lose too fast. You can go on watching after **Try Again**. | Four different attacks: from the top, from the left, from the right, and from below. Never the same one two times in a row. After 3 dodges it says `The guardian has learned your dodge!`, and then its attacks land later. This is correct. |
| 5 | Press **Esc** while it attacks, wait 5 seconds, and close the menu | The guardian stops and does not hurt you while the menu is open. Then the fight goes on. |
| 6 | Walk a few steps away and do not kick or dodge for 6 seconds. Then kick it 3 times, with a short wait after each kick. | `The guardian has learned your kick!` |
| 7 | Kick it again at once | It covers its head with its arms, and hits back fast |
| 8 | Press **Space** within 5 seconds after step 6 | `The guardian is open!` It stands still for 2 seconds. Kicks in this time count double. |
| 9 | Stand still next to it until the health is `0 / 5` | The Game Over screen opens **one** time |
| 10 | Click **Try Again** | `5 / 5`. The scene does not load again. The explorer is in the middle of the island, and the guardian is back at its place. **King's Crest** is still bright. If one of them runs on the spot for a moment, tell Madeha. |
| 11 | Walk back and win. Change between kicks and dodges. It has full health again. | `The Echo Guardian is beaten!` The objective changes **at once** to `Open the Ancient Gate`. |
| 12 | Watch the guardian | It falls on its knees and stays down. It is gone about 4 seconds after the win. There are no new messages in the Console after that. |
| 13 | Walk to the Ancient Gate and press **E** | First `Press E to open the Ancient Gate`. Then the light inside the gate appears. |
| 14 | Wait about 3 seconds | The ending opens with the sunrise |

## 6. Try the wrong order

Stop Play and press **Play** again. Nothing must open in these steps.

| # | Do this | You should see |
|---|---|---|
| 1 | Walk to the Ancient Gate and press **E** | `The Ancient Gate is locked. Missing: the King's Crest, the power of Life, the power of Light, a win against the Echo Guardian.` All the text is inside the box. |
| 2 | Walk to the Symbol Stones and press **E** | `The symbol stones are locked. Missing: the power of Light.` |
| 3 | Walk to the Shrine and press **E** | `The Shrine is locked. Missing: the Royal Key, the vine bridge.` |
| 4 | Walk between the Shrine and the Spirit Cage until you see a text, and press **E** | `The vine bridge cannot grow yet. Missing: the power of Life.` |
| 5 | Walk to the Spirit Cage. Press **Esc**, then **E**. Press **Esc** again. | The text is hidden while the pause menu is open, and **E** does nothing. The bird is still in the cage. |
| 6 | Press **J**, then **E**. Close the journal. | The same as step 5 |
| 7 | Free the bird. Do **not** grow the bridge. Walk around it to the Shrine and press **E**. | `The Shrine is locked. Missing: the vine bridge.` |

## 7. Test the areas

Stop Play and press **Play** again. Do **not** free the bird. Then each hint is a saved hint, and it shows in which area you are. Press **H** in each place.

| # | Do this | You should see |
|---|---|---|
| 1 | Press **H** at the start | A hint that starts with `Open the old journal` |
| 2 | Press **H** next to the Spirit Cage | `Something small is calling for help nearby.` |
| 3 | Press **H** next to the Shrine, and next to the Symbol Stones | `The Royal Key opens the Shrine.` |
| 4 | Press **H** next to the Echo Guardian | `The Echo Guardian learns from your repeated moves.` |
| 5 | Walk past the guardian until you stand right in front of the Ancient Gate, and press **H** | `The Ancient Gate remains closed.` |

To change an area, move its object or change **Radius**. A yellow circle shows the size when the object is selected.

## 8. Test a missing model

**Do not save the scene after this test.**

| # | Do this | You should see |
|---|---|---|
| 1 | Stop Play. Delete **Kings Crest** from the Hierarchy and press **Play**. | One red message: `The object "Kings Crest" is missing.` This red message is correct. The rest of the game still works. |
| 2 | Stop Play. Open another scene and choose **Don't Save**. | The Island scene still has the Kings Crest |

## 9. After the test

- If sections 2 to 7 are right, commit `Island.unity`, `RealGuardian_Rigged.fbx.meta`, and the new `Guardian.controller` with its `.meta` file on the `guardian-fight` branch. Without them, the guardian is not in the scene, or has no animations, for the rest of the team.
- **Before the demo:** select `Guide` and switch **Fake Mode** off, or the guide only shows a test hint.
