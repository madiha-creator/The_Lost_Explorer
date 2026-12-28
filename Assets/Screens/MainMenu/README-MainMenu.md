# The Lost Explorer - Main Menu screen

Built 2026-12-28. No existing file was edited; the project README.md is untouched.

## Folder rule: one folder per screen, named after the screen
Every screen lives in its own folder named after the screen, with its scene,
scripts and resources inside, so nobody's work breaks anyone else's:

- Assets/Screens/MainMenu/   <- this screen
- Assets/Screens/HUD/        <- future
- Assets/Screens/PauseMenu/  <- future
- Assets/Screens/Journal/    <- future
- Assets/Screens/Dialogue/   <- future
- Assets/Screens/GameOver/   <- future
- Assets/Screens/Ending/     <- future
- Assets/Screens/Loading/    <- future

## How to open and play
1. Open this project in Unity.
2. Menu: Screens > Main Menu > Open Main Menu Scene (or Create Main Menu Scene if the scene is missing).
   Scene file: Assets/Screens/MainMenu/Scenes/MainMenu.unity
3. Game view aspect 16:9, press Play.
4. Play (or Enter) loads the Loading scene. How to Play shows controls. Settings has music/SFX volume sliders saved in PlayerPrefs. Quit stops Play mode in the editor. Esc closes panels.
5. Buttons turn golden and pop up bigger on hover, with hover/click sounds and looping background music (Settings sliders control the volumes).

## Honest note
Background is a looping Google Flow video made from the approved main menu picture (Assets/Screens/MainMenu/Resources/MainMenuBackgroundLoop.mp4, 8s, muted, real movement, crossfade loop, no text/buttons in the video) with the original-style logo (stone-carved LOST EXPLORER, golden THE, golden compass emblem in the middle, ornamental line below; Assets/Screens/MainMenu/Resources/LostExplorerLogo.png, transparent, top-centre, responsive width, fade-in) and wooden-style buttons over it, gold hover pop and floating golden dust. The concept image (MainMenuBackground.jpg) remains only as a static fallback behind the video while it prepares. Real 3D island/explorer/bird assets come later; no gameplay is faked.

## Files in this screen folder
- Assets/Screens/MainMenu/Scenes/MainMenu.unity
- Assets/Screens/MainMenu/Scripts/MainMenuController.cs
- Assets/Screens/MainMenu/Scripts/Editor/MainMenuSceneBuilder.cs
- Assets/Screens/MainMenu/Resources/MainMenuBackgroundLoop.mp4 (Flow video background)
- Assets/Screens/MainMenu/Resources/LostExplorerLogo.png (original-style logo with compass emblem)
- Assets/Screens/MainMenu/Resources/MainMenuBackground.jpg (fallback image)
- Assets/Screens/MainMenu/Resources/music-call-to-adventure.wav
- Assets/Screens/MainMenu/Resources/ui-click.wav
- Assets/Screens/MainMenu/Resources/ui-hover.wav
- Assets/Screens/MainMenu/README-MainMenu.md (this file)

## Music credit
Music: "Call to Adventure" Kevin MacLeod (incompetech.com), Licensed under Creative Commons: By Attribution 4.0 License.
