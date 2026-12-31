# Journal Screen

The story pages that the explorer can read. It has not run inside Unity yet.

- J opens it, but not while another screen is open. J or Esc closes it. Buttons: Back, Close, Next.
- Each page has parts. A part is shown when its `unlock` flag is set. A page without a visible part is hidden.
- Opening it the first time sets `GameFlag.JournalRead`.
- When the puzzle is solved, a short message is shown for about 5 seconds. It does not stop the player.

Files:

- `Resources/journal_entries.json`: the pages and the message. `unlock` must be the exact name of a `GameFlag`, or empty.
- `Scripts/JournalController.cs`: builds the screen from code. Put one in the game scene.
- `Scripts/JournalBook.cs`, `JournalReader.cs`, `PuzzleMessage.cs`: the logic, without Unity code. Tested in `Tools/LogicTests`.
- `Scripts/JournalTester.cs`: test buttons
- Unity menu: **Screens > Journal > Create Test Scene**

How to test and use it: `Docs/UI_Test_For_Qurat.md`

Keep all Journal files inside this folder.
