# Loading Screen

Folder ready aur screen ban chuki hai.

## Kya bana hai
- `Scenes/Loading.unity` — loading scene
- `Scripts/LoadingController.cs` — poori UI runtime par banata hai
- `Scripts/Editor/LoadingSceneBuilder.cs` — Unity menu: **Screens > Loading > Create Loading Scene / Open Loading Scene**
- `Resources/LoadingBackgroundLoop.mp4` — 8 second, 1280x720, takreeban 4.0 MB Google Flow se bani real-movement loop video (badal, jharna, patte, jugnu aur spirit bird sab asal mein move karte hain; loop point par halka crossfade hai). Video infinite loop mein chalti hai, awaz band hai.
- `Resources/music-heroic-age.wav` — "Heroic Age" background music, loop mein, Settings ke MusicVolume slider ki saved value ke hisaab se.
- `Resources/LoadingLogo.png` — Main Menu wala hi original-style logo (pathar walay LOST EXPLORER haroof, sunehra THE, beech mein compass), transparent background, screen ke top-centre par takreeban 45% width, aspect preserved, halka fade-in. Unique Resources naam hai taake Main Menu ke logo se takrao na ho.

Screen par: upar wahi logo, neechay golden loading bar, "Loading..." aur percentage, aur tip panel: "Tip: Press H to ask the spirit bird for a hint."

## Demo mode
Abhi island scene nahi bana, is liye bar demo mode mein takreeban 6 second mein bhar jata hai, phir "Ready!" aur "Press any key" aata hai. Koi team scene fake-load nahi hota.

## Asal loading se connect karna (baad mein)
Jab island scene tayyar ho, loading shuru karne wali script se:

```csharp
var op = SceneManager.LoadSceneAsync("IslandSceneName");
op.allowSceneActivation = false;
while (!op.isDone)
{
    loadingController.SetProgress(Mathf.Clamp01(op.progress / 0.9f));
    if (op.progress >= 0.9f) { /* Press any key ke baad */ op.allowSceneActivation = true; }
    yield return null;
}
```

`SetProgress(0..1)` call hotay hi demo mode band ho jata hai aur bar asal progress dikhata hai.

## Note
Background video Google Flow se bani hui real-movement video hai aur install ho chuki hai (28 Dec 2026) — sab kuch asal mein move ho raha hai, chirya bhi. Sirf `Resources/LoadingBackgroundLoop.mp4` file usi naam aur usi path par replace hui hai, script, scene aur UI nahi badla. Background animated artwork ki video hai, asal 3D island nahi.

## Music credit
Music: "Heroic Age" Kevin MacLeod (incompetech.com), Licensed under Creative Commons: By Attribution 4.0 License.
