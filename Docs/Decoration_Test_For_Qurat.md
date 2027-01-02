# Decoration test for Qurat

The jungle decoration has **not run inside Unity yet**. Please do these steps and send Madeha the results.

The pictures below are previews made in Blender, with the same models and the same places. Colours, light and the pose of the explorer are different in Unity. Compare **where things stand**, not the colours.

## 1. Get ready

1. Get the `island-decoration` branch and open the project in Unity 6000.6.12f1. Wait until Unity finishes importing. The Console has no red messages.
2. Click **Screens > Island > Open Island Scene**.
3. If the scene has no `Island Gameplay` and no `Echo Guardian`, do section 2 of `Docs/Island_Test_For_Qurat.md` first.

Do **not** commit `Island.unity` on this branch.

## 2. The menu

| # | Do this | You should see |
|---|---|---|
| 1 | Click **Screens > Island > Add Decoration** | One new object `Decoration`. The Console says 251 objects and about 80,500 triangles. Please send the real number. |
| 2 | Select `Symbol Stones` | Rotation Y is 195 (or -165, which is the same) |
| 3 | Click the menu again | Still only **one** `Decoration`, and nothing moved |
| 4 | Press **Ctrl+Z** two times | `Decoration` is gone and the stones have rotation Y 15 again |
| 5 | Press **Ctrl+Y** two times | Everything is back, also the brown path |

## 3. Six places to check

Press **Play** and walk to each place. Take one screenshot of each and compare it with the picture.

**Start.** Grass and flowers on both sides. The ground is not one big blurred picture.

![Start](Decoration_Preview/start.jpg)

**Spirit Cage.** The path goes to the cage. No plants near the cage and the Royal Key.

![Spirit Cage](Decoration_Preview/cage.jpg)

**Vine bridge.** The path goes under the bridge. No plants on the bridge or at its ends. The bridge shows only after the bird is free.

![Vine bridge](Decoration_Preview/bridge.jpg)

**Symbol Stones.** You see sun, leaf, moon, mountain from left to right.

![Symbol Stones](Decoration_Preview/stones.jpg)

**Guardian.** No plants where you fight.

![Guardian](Decoration_Preview/guardian.jpg)

**Ancient Gate.** The way to the gate is free. The picture is without the guardian.

![Ancient Gate](Decoration_Preview/gate.jpg)

## 4. While you play

| # | Do this | You should see |
|---|---|---|
| 1 | Walk along the whole path | The brown path does not flicker, also where it crosses itself |
| 2 | Walk around grass, ferns and flowers | You see them from every side, and they have no shadow |
| 3 | Look at plants, rocks and logs | Nothing floats above the ground |
| 4 | Walk to the left, right and far end of the map | No tree hides the explorer |
| 5 | Look at palms, pines and bushes | Write down if leaves are missing from one side. Their materials were not changed. |
| 6 | Stand in front of each stone and press **E** (after the Shrine is open) | The prompt and the touch are for the stone in front of you. The order moon, mountain, leaf, sun works. |

## 5. Web build

Save the scene only on your computer and make a Web build. Play for two minutes in Chrome. It must run as smoothly as before. If not, send the frame rate with and without `Decoration`.
