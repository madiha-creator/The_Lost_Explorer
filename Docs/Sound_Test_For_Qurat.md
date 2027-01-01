# Sound test for Qurat

The sounds have **not run inside Unity yet**. Please do these steps and send Madeha the results.

If something is different from the "You should hear" column, send the section and step number, and any red or yellow message.

## 1. Get ready

1. Get the `game-sounds` branch and open the project in Unity 6000.6.12f1. Wait until Unity finishes importing.
2. Use headphones. In the **Game** window, **Mute Audio** must be off.
3. Open **Window > General > Console** and click **Clear**. Switch off **Collapse**.
4. If the Island scene has no `Island Gameplay` and no `Echo Guardian`, do section 2 of `Docs/Island_Test_For_Qurat.md` first. The sounds themselves need no setup.
5. Press **Play** in the Island scene. The Hierarchy has one `GameSounds`. There is no message that starts with `[Sound]`.

Do **not** commit `Island.unity` on this branch.

**Known problem:** the files `footstep` and `jungle_loop` are almost silent. Turn your volume up for them, but turn it down again before the guardian. Please tell Madeha if you can hear them at a normal volume.

## 2. The player

| # | Do this | You should hear |
|---|---|---|
| 1 | Stand still and listen | Only the jungle, very quiet. It goes on for more than 20 seconds. Listen for a gap when it starts again. |
| 2 | Walk, then hold **Shift** and run | Quiet steps, and faster steps while running. They stop when you stop. |
| 3 | Press **K** one time, then click the left mouse button one time | One kick sound each time |
| 4 | Press **Space** one time | One dodge sound |
| 5 | Walk against the end of the map | No steps when the explorer does not move |

## 3. The island

Play in the normal order.

| # | Do this | You should hear |
|---|---|---|
| 1 | Free the bird | The bird sound one time. It goes on while the dialogue is open. |
| 2 | Press **Space** to close the dialogue | No dodge sound |
| 3 | Press **E** at the vine bridge | The bridge sound one time, when the bridge starts to grow |
| 4 | Open the Shrine. Touch one correct stone, then a wrong one | The stone sound each time |
| 5 | Touch all four stones in the right order | The stone sound four times. With the last one, also the puzzle sound. |

## 4. The guardian

| # | Do this | You should hear |
|---|---|---|
| 1 | After you have the Crest, stand far away from the guardian, then walk to it | Its steps get louder when it is near. Far away you hear nothing. |
| 2 | Let it attack you | The attack sound when each attack starts. The hit sound only when the health goes down. |
| 3 | Dodge an attack at the right time | The attack sound, but no hit sound |
| 4 | Press **Esc** during an attack | The guardian is silent at once |
| 5 | Stand still until the health is `0 / 5` | One last hit sound. Then no fight sounds while the Game Over screen is open. |
| 6 | Click **Try Again** | No extra step sound when the explorer moves to the middle of the island |
| 7 | Win the fight | The fall sound one time |
| 8 | Open the Ancient Gate | The gate sound one time |

The guardian must be the loudest sound. The steps and the jungle must be the quietest.

## 5. Screens and volume

| # | Do this | You should hear |
|---|---|---|
| 1 | Press **J**. Press **K**, **Space** and **W** while the journal is open | No steps, kicks or dodges. The jungle goes on. |
| 2 | Press **Esc**, open **Settings**, and move **Music Volume** | The jungle gets louder and quieter **while** you move the slider |
| 3 | Set **Sound Effects Volume** to 0, close the menu, and kick | No kick sound, but the jungle is still there |
| 4 | Set **Sound Effects Volume** up again and kick | The kick sound is back |
| 5 | Press **Esc** and click **Main Menu** | All island sounds stop |
| 6 | In the main menu, set the music to 0 and click **Play** | The loading screen has no music |
| 7 | Do step 6 again with the music at full volume | The loading screen has music |

## 6. A missing file

1. Stop Play. Move `Assets/Audio/Resources/Sounds/kick.mp3` and its `.meta` file to your desktop.
2. Press **Play** and kick. You should see **one** yellow message that `kick.mp3` is missing. The game works without the kick sound.
3. Stop Play and move **both** files back.

## 7. Web build

You need **Web Build Support** in Unity Hub. Only check the sound here.

1. Make a Web build and open it in Chrome, and also in Firefox if you have it.
2. Play from the main menu to the Island. You should hear the jungle.
3. Kick, walk and free the bird. The sounds must not be late.
4. Move both sliders in the pause menu. They must work at once.
5. To test the first click: in the build settings, switch off **MainMenu** and **Loading**, so the game starts in the Island. Build again, reload the page, and wait 10 seconds **without** touching anything. Silence is correct. Then press **W**. The jungle starts.
6. Switch the two scenes on again. Do **not** commit the build settings.
