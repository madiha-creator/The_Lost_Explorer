# The_Lost_Explorer

A Unity 6 (`6000.6.12f1`) adventure game project with an AI-powered Island Guide hint backend.

## Current Progress (3 Screens / Scenes Built)

So far, **3 scenes/screens** have been implemented under `Assets/Screens/` (each in its own isolated folder with its scene, scripts, and resources):

### 1. Main Menu (`Assets/Screens/MainMenu/`)
- **Scene:** `Assets/Screens/MainMenu/Scenes/MainMenu.unity`
- **Scripts:**
  - `Scripts/MainMenuController.cs` — Handles menu actions, panels, audio volumes, and scene transitions.
  - `Scripts/Editor/MainMenuSceneBuilder.cs` — Adds Unity editor menu `Screens > Main Menu > Open Main Menu Scene / Create Main Menu Scene`.
- **Visuals & UI:**
  - 8s looping Google Flow background video (`Resources/MainMenuBackgroundLoop.mp4`, muted) with static fallback image (`Resources/MainMenuBackground.jpg`).
  - Transparent title logo with compass emblem (`Resources/LostExplorerLogo.png`) and floating golden dust effect.
  - Wooden-style buttons with golden hover pop-up animation (`Play`, `How to Play`, `Settings`, `Quit`).
- **Functionality & Audio:**
  - **Play** (or `Enter`) loads the `Loading` scene.
  - **How to Play** displays controls; **Settings** provides Music & SFX volume sliders saved in `PlayerPrefs`; `Esc` closes open panels.
  - Looping background music (`Resources/music-call-to-adventure.wav`) plus UI hover and click sounds (`Resources/ui-hover.wav`, `Resources/ui-click.wav`).

### 2. Loading Screen (`Assets/Screens/Loading/`)
- **Scene:** `Assets/Screens/Loading/Scenes/Loading.unity`
- **Scripts:**
  - `Scripts/LoadingController.cs` — Builds and controls the loading UI at runtime (supports `SetProgress(0..1)` for async scene loading, plus a ~6s demo mode until the island scene is ready).
  - `Scripts/Editor/LoadingSceneBuilder.cs` — Adds Unity editor menu `Screens > Loading > Create Loading Scene / Open Loading Scene`.
- **Visuals & UI:**
  - 8s looping Google Flow background video (`Resources/LoadingBackgroundLoop.mp4`, muted).
  - Transparent logo (`Resources/LoadingLogo.png`) at top-center, golden loading bar with `"Loading..."` and percentage, and hint tip (`"Tip: Press H to ask the spirit bird for a hint."`).
  - Shows `"Ready!"` and `"Press any key"` once loading completes.
- **Functionality & Audio:**
  - Looping background music (`Resources/music-heroic-age.wav`) synced with the saved `LE_MusicVolume` setting.
  - Automatically loads the `Island` scene when any key/mouse button is pressed after loading finishes (or after 4s).

### 3. Island Gameplay Scene (`Assets/Screens/Island/`)
- **Scene:** `Assets/Screens/Island/Scenes/Island.unity`
- **Flow:** `MainMenu -> Loading -> Island`
- **Scripts:**
  - `Scripts/IslandPlayerController.cs` — Player movement. Keys: `WASD` move, `Shift` run, `K` or left click kick, `Space` dodge, `E` interact, `J` journal, `H` hint, `Esc` pause.
  - `Scripts/Editor/IslandSceneBuilder.cs` — Editor helper to build/open the `Island` scene.

## Upcoming Screen Folders
Placeholder folders are set up under `Assets/Screens/` for:
- `HUD/`, `PauseMenu/`, `Journal/`, `Dialogue/`, `GameOver/`, `Ending/`

## AI Hint Backend (`Backend/`)
- FastAPI service for **The Island Guide** (`POST /v1/hint`) using Google Gemini with safety checks, rate limiting, and fallback hints. See [Docs/AI_Feature.md](Docs/AI_Feature.md) and [Backend/README.md](Backend/README.md) for details.

## Music Credits
- *"Call to Adventure"* & *"Heroic Age"* by Kevin MacLeod (incompetech.com), licensed under Creative Commons: By Attribution 4.0 License.

## Sound Credits
- Sound effects made with ElevenLabs (elevenlabs.io).
