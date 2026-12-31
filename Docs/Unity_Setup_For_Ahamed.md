# Unity setup for Ahamed

These scripts handle progress, the symbol puzzle, and the AI guide. The game logic is tested outside Unity. **Nothing here has run inside Unity yet**, so please follow the steps and send Madeha the results.

It takes four new objects in the scene, and you do not write any code for the test.

## 1. Open the project

1. Get the `unity-ai` branch and open the project in Unity 6000.6.12f1.
2. Wait until Unity finishes importing.
3. Open **Window > General > Console** and click **Clear**.

You should see no red errors. If you see one, stop and send it to Madeha.

Unity creates a `.meta` file for each new script and folder. Commit those files too, or the script links in the scene can break for the rest of the team.

## 2. Add the objects

Open the game scene. If there is no game scene yet, use `Assets/Scenes/SampleScene`.

For each row: right-click in the **Hierarchy**, choose **Create Empty**, and type the name. Then click **Add Component** in the Inspector and search for the script.

| Object name | Add these scripts |
|---|---|
| `Progress` | `ProgressManager` |
| `Guide` | `AIService` and `GuideController` |
| `ShrinePuzzle` | `SymbolPuzzleController` |
| `Tester` | `GameTester` |

## 3. Fill the fields

Drag the objects from the Hierarchy into these fields:

| Select | Field | Value |
|---|---|---|
| `Progress` | Start Area | `Mountain` |
| `Guide` | AIService: Server Url | `https://the-lost-explorer-blue.vercel.app` (already filled) |
| `Guide` | AIService: Fake Mode | on (already on) |
| `Guide` | GuideController: Progress | drag `Progress` |
| `Guide` | GuideController: Ai | drag `Guide` |
| `ShrinePuzzle` | Progress | drag `Progress` |
| `ShrinePuzzle` | Correct Order | click **+** three times, type `sun`, `moon`, `star` |
| `ShrinePuzzle` | Give Crest When Solved | on (already on) |
| `Tester` | Progress | drag `Progress` |
| `Tester` | Puzzle | drag `ShrinePuzzle` |
| `Tester` | Guide | drag `Guide` |

Save the scene with **Ctrl+S**.

`sun`, `moon`, `star` are only for this test. Type the real symbols later.

## 4. Test without internet use (Fake Mode on)

1. Press **Play**.
2. Select `Tester`. In the Inspector, click the **three dots** on the right of the **Game Tester** title. The test actions are at the bottom of that menu.
3. Do the steps below in this order and read the Console.

When Play starts, you should see `[AI] Fake mode is on. The server is not used.`

| # | What to do | What you should see in the Console |
|---|---|---|
| 1 | **Ask the guide** | `Hint: Open the old journal and read it. Then follow the pass down the mountain.` |
| 2 | **3 Open the shrine, get Light** | `The shrine is closed. The Royal Key is missing.` |
| 3 | **4 Press the symbols** | `The symbols need Light first.` (3 times) |
| 4 | **1 Read the journal** | `JournalRead: True` |
| 5 | **2 Free the bird, get Life and Royal Key** | `BirdFreed: True`, `Awakening level: 1`, `HasLife: True`, `HasRoyalKey: True` |
| 6 | Set **Area** to `Jungle`, then **Ask the guide** | `Hint loading: True`. After 1 second: `Hint loading: False` and `Hint: (Test hint) Look where the light touches the stone.` |
| 7 | **Ask the guide** again within 6 seconds of step 6 | `Hint: The bird has given you the Royal Key. Use Life to grow the vine bridge.` There is no loading message. |
| 8 | **3 Open the shrine, get Light** | `HasLight: True` |
| 9 | Set **Symbols To Press** to `sun,star`, then **4 Press the symbols** | `Correct symbols: 1`, then `Wrong symbol. Start again.` |
| 10 | Set it back to `sun,moon,star`, then **4 Press the symbols** | `Correct symbols: 1`, `2`, `3`, then `PuzzleSolved: True`, `Awakening level: 2`, `HasCrest: True`, `Puzzle solved.` |
| 11 | **4 Press the symbols** again | Nothing new |
| 12 | **6 Open the gate** | `The gate is closed. Something is missing.` |
| 13 | **5 Beat the guardian** | `GuardianBeaten: True` |
| 14 | **6 Open the gate** | `GateOpened: True`, `Awakening level: 3` |
| 15 | **Reset** | Every flag with `False`, `Awakening level: 0`, `Correct symbols: 0`, and at the end `Reset. Level: 0` |

Most messages start with `[Test]`. If a repeated message shows only once, switch off **Collapse** in the Console.

## 5. Test the real server

1. Stop Play. Changes made during Play are lost.
2. Select `Guide`, switch **Fake Mode** off, and save the scene.
3. Press **Play**. After a few seconds you should see `[AI] Server is ready: {"status":"ok"}`.
4. On `Tester`, do **1 Read the journal**, then **2 Free the bird, get Life and Royal Key**.
5. Set **Area** to `Shrine` and click **Ask the guide**.

You should see `Hint loading: True`, then `Hint loading: False` and a short hint. The words are different each time.

The first hint can take about 5 seconds. Unity waits up to 8 seconds. After that you see a yellow message, `No hint from the server`, and a saved hint. That is correct. Ask again.

If the scene already has a player, walk around while the hint loads. The player should move normally.

## 6. Test the problems

| What to do | What you should see |
|---|---|
| Fake Mode off, switch off Wi-Fi, press Play, do **2 Free the bird, get Life and Royal Key**, then **Ask the guide** | Yellow messages and a saved hint. No red errors, and the game does not freeze. |
| Stop Play, remove all symbols from **Correct Order**, press Play | Red message: `Check the Correct Order list. The puzzle has no correct order.` Put the symbols back after this test. |

## 7. Connect the real game

Give each script a field and drag the object in:

```csharp
[SerializeField] private ProgressManager progress;
```

| When | Call |
|---|---|
| The player enters an area | `progress.SetArea(GameArea.Jungle);` |
| The journal is read | `progress.State.Set(GameFlag.JournalRead);` |
| The bird is free | `progress.State.Set(GameFlag.BirdFreed);` |
| The player gets Life, the key, or Light | `progress.State.Set(GameFlag.HasLife);` and `HasRoyalKey`, `HasLight` |
| Before the shrine door opens | `if (progress.State.CanOpenShrine)` |
| The guardian is beaten | `progress.State.Set(GameFlag.GuardianBeaten);` |
| Before the gate opens | `if (progress.State.CanOpenGate)`, then `progress.State.Set(GameFlag.GateOpened);` |
| The game starts again | Load the scene again, or call `progress.ResetProgress();` |

**Areas:** if nobody calls `SetArea`, the guide always gives mountain hints.

**Symbol stones:** each stone calls `Press` on `SymbolPuzzleController` with its own name, for example `Press("sun")`. For a UI button, use **On Click > + > drag `ShrinePuzzle` > SymbolPuzzleController > Press (string)** and type the name. Use **On Progressed**, **On Failed**, and **On Solved** for lights and sounds.

**King's Crest:** solving the puzzle gives the crest at once. Keep **Give Crest When Solved** on. You do not need a pickup.

**Hint panel and H key (Qurat):** connect to the `GuideController` like this:

```csharp
[SerializeField] private GuideController guide;

private void OnEnable()
{
    guide.HintLoading += ShowLoading;   // void ShowLoading(bool loading)
    guide.HintReady += ShowHint;        // void ShowHint(string hint)
}

private void OnDisable()
{
    guide.HintLoading -= ShowLoading;
    guide.HintReady -= ShowHint;
}
```

The H key calls `guide.RequestHint("");` and a question box calls `guide.RequestHint(text);`. While a hint is loading, more requests are ignored. Saved hints appear at once, without a loading message.

Loading can take up to 8 seconds. Show only a small message during that time. Do not pause the game, block the controls, or cover the screen.

**Before the demo:** switch **Fake Mode** off, and remove `Tester` from the scene.

## 8. Send this to Madeha

- Red errors from step 1, if any
- The numbers from step 4 that did not match
- Step 5: did a real hint appear, how long did it take, and could the player move while waiting?
- Step 6: did both tests match?
