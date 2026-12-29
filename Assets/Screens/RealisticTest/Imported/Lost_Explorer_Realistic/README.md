# The Lost Explorer: Realistic Models (Style B)

Made in Blender for our game. **Not tested in Unity yet**, so please try steps 1 to 4 on one computer first.

## Set up in Unity

1. Drag the whole `Lost_Explorer_Realistic` folder into `Assets`. Wait for the import to finish.
2. In the top menu choose **Tools > Lost Explorer > Set Up Realistic Materials**.
3. Check the Console. It should say `... models connected, 0 missing`.
4. Drag `Characters/RealExplorer_Rigged` and `Nature/Awake/RealTree_A_Awake` into the scene and look at them.

If the menu does not appear, look in the Console for a red error and send it to Madeha.

## Characters (explorer and guardian)

Click the FBX, open the **Rig** tab, set Animation Type to **Humanoid**, press Apply. Both use the same 21 bone names, so free Mixamo animations can work on both.
The models have **no animations inside**. The backpack is a separate part, so it can be hidden.

| Model | Triangles | Width x Height x Depth (m) |
|---|---|---|
| RealExplorer_Rigged | 75,264 | 1.81 x 1.83 x 0.66 |
| RealGuardian_Rigged | 9,090 | 5.12 x 2.75 x 1.44 |

## Props

| Model | Triangles | Width x Height x Depth (m) |
|---|---|---|
| RealAncientGate | 13,199 | 4.61 x 4.38 x 1.82 |
| RealCaveCrystals | 2,024 | 1.66 x 1.71 x 0.99 |
| RealJournal | 3,268 | 0.20 x 0.07 x 0.30 |
| RealKingsCrest | 2,412 | 0.30 x 0.47 x 0.10 |
| RealRoyalKey | 5,800 | 0.13 x 0.36 x 0.04 |
| RealShrine | 23,314 | 4.21 x 4.30 x 4.41 |
| RealSpiritCage | 12,112 | 1.10 x 1.38 x 1.12 |
| RealSymbolStones | 7,594 | 2.94 x 1.31 x 0.92 |
| RealVineBridge | 13,340 | 5.34 x 1.70 x 1.56 |

Separate parts you can switch on and off from code:

- `RealAncientGate_Portal`: hide it until the gate opens.
- `RealSpiritCage_Bird`: move or hide it when the bird is freed.
- `RealSymbolStones_Symbol1_Sun`, `_Symbol2_Leaf`, `_Symbol3_Moon`, `_Symbol4_Mountain`: swap each to the asleep `glow` material until it is touched.

## Nature

Every nature model has an **Awake** and an **Asleep** version with the same position and scale, so one can replace the other.
For props, use the materials in `Materials_Asleep` to make them look asleep.

| Model | Triangles | Width x Height x Depth (m) |
|---|---|---|
| RealFern | 312 | 1.98 x 0.49 x 1.78 |
| RealGrass | 8 | 0.72 x 0.58 x 0.81 |
| RealRock_Large | 3,480 | 2.03 x 1.55 x 1.62 |
| RealRock_Medium | 3,480 | 1.32 x 0.83 x 1.14 |
| RealRock_Small | 3,480 | 0.64 x 0.54 x 0.58 |
| RealTree_A | 10,256 | 6.48 x 9.90 x 6.07 |
| RealTree_B | 11,482 | 7.40 x 10.34 x 6.55 |
| RealTree_C | 10,256 | 6.31 x 8.07 x 5.04 |
| RealBush | 564 | 1.90 x 1.28 x 1.85 |
| RealCliff | 7,764 | 4.99 x 4.02 x 3.62 |
| RealFallenLog | 1,716 | 3.82 x 1.37 x 2.34 |
| RealFlowers | 10 | 0.95 x 0.88 x 1.02 |
| RealMountain | 17,999 | 49.85 x 27.61 x 51.08 |
| RealPalm | 2,496 | 4.31 x 6.11 x 4.42 |
| RealPine | 2,390 | 4.60 x 7.93 x 4.52 |
| RealVines | 52 | 1.83 x 2.15 x 0.24 |
| RealWaterfall | 16,718 | 6.72 x 5.85 x 5.26 |

`RealWaterfall_Awake_Water` is a separate part. To make the water move, scroll the `waterfall` material's Y offset.

## Ground

Use `grassground.jpg` and `soil.jpg` as Terrain layers (tile size about 3). The `_asleep` versions are for the sleeping island.

## Keep the game fast

- These models are heavier than the low-poly set. Test one area in the browser build before using them everywhere.
- The explorer is the heaviest single model. Use only one in a scene.
- Place grass and flowers as Terrain details, or keep them to a few hundred.
- For the browser build, set texture Max Size to 512 for small things.

## Credits

The explorer's body is based on the MakeHuman base mesh, which is CC0 (free to use). Everything else was made for this game.
