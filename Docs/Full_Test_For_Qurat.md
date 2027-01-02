# Full test for Qurat: the whole island in one play

This guide tests everything together: gameplay, guardian, decoration, sounds, and the new awakening. The island starts grey and asleep, and it wakes up while you play.

The awakening has **not run inside Unity yet**. Please do these steps and send Madeha the results. If something is different, send the section and step number, a screenshot, and any red or yellow message.

**The keys:** WASD move, Shift run, K or left click kick, Space dodge, E interact, J journal, H hint, Esc pause.

**More details, if something is wrong:** [gameplay and guardian](Island_Test_For_Qurat.md), [decoration](Decoration_Test_For_Qurat.md), [sounds](Sound_Test_For_Qurat.md), [health](Health_Test_For_Qurat.md), [screens](UI_Test_For_Qurat.md).

## 1. Set up the scene

Get the `island-awakening` branch and open the project in Unity 6000.6.12f1. Wait for the import. The Console must have no red messages.

Click these menus **in this order**. Do not click **Create Island Scene**.

| # | Click | You should see |
|---|---|---|
| 1 | **Screens > Island > Open Island Scene** | The island in full colour |
| 2 | **Screens > Island > Add Gameplay** | `The gameplay is ready` or `Everything is already in the scene` |
| 3 | **Screens > Island > Add Guardian** | `Echo Guardian` in front of the gate, or a yellow message that it is already there |
| 4 | **Tools > Lost Explorer > Set Up Guardian Animations** | `8 animations are ready` and `The guardian is connected` |
| 5 | **Screens > Island > Add Decoration** | One object `Decoration`, and the brown path |
| 6 | **Screens > Island > Add Awakening** | `The island can wake up now.` One object `Island Awakening`. All its fields are filled, and it has 15 materials. |
| 7 | **Add Awakening** again | `Nothing changed.` Still only one `Island Awakening`. |
| 8 | Save with **Ctrl + S** | The island is still in full colour. It is grey only while you play. |

Do **not** commit `Island.unity` on this branch.

## 2. Play the full game once

Use headphones. Press **Play**.

| # | Do this | You should see | You should hear |
|---|---|---|---|
| 1 | Look around at the start | **Everything is asleep:** grey plants, grey ground, cold light, light grey fog. No flowers. It is grey, but **not dark**: you see the lighter path, the cage, the stones and the gate. The explorer has normal colours. | The quiet jungle |
| 2 | Press **J**, read, and close the journal | The objective `Free the spirit bird` | No steps while it is open |
| 3 | Walk along the path to the Spirit Cage and press **E** | The bird goes away and its dialogue opens. **Level 1:** in about 2 seconds, colour spreads from the cage over the ground, the path and the plants, up to 12 metres. Flowers appear there. The rest stays grey. Light and fog stay the same. | The bird |
| 4 | Close the dialogue. Walk left and press **E** at `grow the vine bridge` | The bridge grows. It is green, also on the grey ground. | The bridge |
| 5 | Walk over the bridge to the Shrine and press **E** | **Light** is bright in the HUD | Steps |
| 6 | At the Symbol Stones press **E** at **moon**, **mountain**, **leaf**, **sun** | The gold message and the Kings Crest. **Level 2:** in about 3 seconds, colour spreads from the stones over the middle of the island, up to 20 metres. The light gets warmer and the fog thinner. Only the outer part stays grey, for example the mountain and the waterfall rocks. | The stone sound four times, then the puzzle sound |
| 7 | Walk to the Echo Guardian and win: change between kicks and dodges | `The Echo Guardian is beaten!` If you lose, click **Try Again**: the island **stays** at level 2. | Its steps, attacks and fall |
| 8 | Press **E** at the Ancient Gate | The light inside the gate. **Level 3:** in less than 2.5 seconds, colour spreads from the gate over the whole island. Warm light and no fog. | The gate |
| 9 | Do not touch anything | After about 3 seconds the ending opens with the sunrise. The wave is finished **before** that. | |

Look carefully at these things while you play:

- The edge of the colour on the ground and on the path is **soft**, without a hard line.
- Nothing is pink. Pink means that the new ground shader does not work.
- The explorer, the guardian, the Royal Key, the Kings Crest, the symbols on the stones and the gate light never turn grey.
- The water of the waterfall stays blue at every level. This is expected, because it has no asleep material.

## 3. Short extra tests

| # | Do this | You should see |
|---|---|---|
| 1 | Stop Play | The scene has its colours again. Git shows no changed `.mat` file. |
| 2 | Press **Play**, free the bird, and press **Esc** at once. Wait 5 seconds and close the menu. | The wave stops in the menu and then goes on |
| 3 | Stop Play. Add the component `GameTester` to an empty object. Fill its three fields with `Progress`, `ShrinePuzzle` and `Guide`. Press **Play** and free the bird. Then click the three dots of `GameTester` and choose **Reset**. | The whole island is grey again at once. When you free the bird again, the wave comes again. |
| 4 | Stop Play. Select `Island Awakening`, and set one element of **Asleep Materials** to **None**. Press **Play**. | **One** yellow message that names the missing material. The game works, and only these plants stay in colour. |
| 5 | Stop Play. Open another scene and choose **Don't Save**. | The saved scene has no `GameTester`, and all 15 materials |

## 4. Web build

Make a Web build and play steps 1 to 9 of section 2 again in Chrome.

- The light grey fog at the start must be there, like in the editor. If you see no fog, tell Madeha.
- It must run smoothly, also while the colour spreads. If not, send the frame rate before, during and after a wave.
