# Dialogue Screen

Text box shown when the spirit bird or another character speaks to the explorer. It has not run inside Unity yet.

- `Resources/dialogue_lines.json`: the conversations
- `Scripts/DialogueController.cs`: builds the box from code. Call `Show(speaker, lines)` or `ShowById(id)`.
- `Scripts/DialogueQueue.cs`, `DialogueStore.cs`, `DialogueTriggers.cs`: the logic, without Unity code. Tested in `Tools/LogicTests`.
- `Scripts/DialogueTester.cs`: test buttons
- Unity menu: **Screens > Dialogue > Create Test Scene**

Space, Enter or a click shows the next line. The player stops while the box is open (`Assets/Screens/Shared/Scripts/UiLock.cs`).

How to test and use it: `Docs/UI_Test_For_Qurat.md`

Keep all Dialogue files inside this folder.
