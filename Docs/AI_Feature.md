# AI Feature: The Island Guide

## What it does

When players are stuck, they can ask the island guide for help. The guide answers with one short hint. It knows which area the player is in, how awake the island is, and which clues they have found.

The guide's voice grows with the island:

| Awakening level | Voice |
|---|---|
| 0 | A faint voice from the journal, because the spirit bird is still trapped |
| 1 | The bird, weak and sleepy |
| 2 | The bird, clearer and warmer |
| 3 | The bird, strong and hopeful |

The guide can also be wise, funny, or mysterious.

## How it works

1. The game sends the area, level, clues, and the player's question to our server.
2. The server checks the request and writes a prompt for the AI.
3. The AI, Google Gemini (`gemini-3.5-flash-lite`), has 4 seconds to answer.
4. The server checks the answer.
5. The game shows the hint.

If the AI fails, is slow, or gives a bad answer, the server sends a hint written by our team instead. The player always gets help.

## How we keep it safe

- **AI never controls the game.** It only returns text. It cannot open doors, give items, or change rules.
- **It cannot give away the puzzle.** The server never receives the solution, so the AI does not know it.
- **Every answer is checked.** It must not be empty, must have at most 2 sentences and 200 characters, and must have no links or unsafe words.
- **The player's question is marked as player text.** The AI is told not to follow instructions inside it.
- **The API key stays on the server.** It is never in the game, in replies, or in logs.
- **Player questions go to Google.** We send them with storage turned off. On the free plan, Google may still use the text to improve its products, so players should not type personal information.
- **There is a limit** of about 10 requests per minute from one IP address. Players cannot avoid it by sending a false address. The count is kept in memory, so it is approximate when our host, Vercel, runs several copies of the server.

## Current status

| Part | Status |
|---|---|
| Hint server, checks, and fallback hints | Working and tested |
| Real AI | Connected and tested with Google Gemini. A mock AI with fixed replies is the default, so the server also runs without a key |
| Online server | Running on Vercel: `https://the-lost-explorer-blue.vercel.app` |
| Prompts and fallback hints | Working text. Anila writes the final wording |
| Create your own island from a mood | Planned |
