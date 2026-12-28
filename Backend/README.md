# The Lost Explorer: Backend

A small server that gives the player short hints from the island guide.
If the AI fails or is too slow, the server sends a ready-made hint instead, so the player always gets an answer.

The server can use two AIs:

- **mock** (default): a stand-in with fixed replies. It needs no API key and no internet.
- **gemini**: the real AI, Google Gemini. It needs an API key.

## Setup

You need Python 3.11 or newer. The project is tested with the version in `.python-version`. Open a terminal in the `Backend` folder.

**Windows (PowerShell)**

```powershell
python -m venv .venv
.venv\Scripts\Activate.ps1
python -m pip install -r requirements.txt
```

If PowerShell says that running scripts is disabled, run this first, then activate again. It only affects the open window:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

**Mac and Linux**

```bash
python3 -m venv .venv
source .venv/bin/activate
python -m pip install -r requirements.txt
```

When you open a new terminal later, only run the activate line again.

## Start the server

```
uvicorn app.main:app --reload
```

The server runs at `http://127.0.0.1:8000`. Press Ctrl+C to stop it.

Open `http://127.0.0.1:8000/docs` in a browser to try each endpoint without writing code. This page needs internet to load. The rest of the server does not.

## Use the real AI

1. Create a key in [Google AI Studio](https://aistudio.google.com/apikey).
2. Copy `.env.example` to `.env`, if you do not have a `.env` file yet.
3. Change these lines in `.env`:

   ```
   AI_PROVIDER=gemini
   AI_API_KEY=your key
   ```

4. Restart the server.

Leave `AI_MODEL` empty to use `gemini-3.5-flash-lite`. Another Gemini model must support the `minimal` thinking level.

If you only get `"source":"fallback"`, read the reason in the server window:

| Reason in the log | What to do |
|---|---|
| `no API key` or `refused the API key` | Check the `AI_API_KEY` line in `.env` |
| `does not know this model` | Check the `AI_MODEL` line in `.env`, or leave it empty |
| `request limit reached` | Wait a minute. If it continues, the free limit for today may be used up |
| `timeout` | The AI took longer than `AI_TIMEOUT_SECONDS` |
| `reply did not pass the checks` | The AI wrote something too long or not allowed. This can happen sometimes |

Google decides the free limit for each project. See yours in [AI Studio](https://aistudio.google.com/rate-limit). All players share it.

## Run the tests

```
pytest
python verify.py
python verify_live.py
```

- `pytest` tests the code. It never calls a real AI.
- `verify.py` starts real servers, sends real requests, and prints PASS or FAIL for each check. You do not need to start the server first. It takes about 15 seconds. It always uses the mock AI.
- `verify_live.py` tests the real AI. It needs the settings from "Use the real AI" and sends 7 requests to Google. It takes about one minute, because the requests are spaced for the free limit. Its search for invented things only knows a list of words, so read the printed hints too. If Google is slow, one check can fail with the reason `timeout`. Then run it again.

`pytest` and `verify.py` use the mock AI even when `.env` says `gemini`.

## Settings

The server works without any settings. To change something, copy `.env.example` to `.env`, edit `.env`, and restart the server.

| Setting | Default | Meaning |
|---|---|---|
| `AI_PROVIDER` | `mock` | Which AI to use: `mock` or `gemini`. |
| `AI_API_KEY` | empty | Key for the real AI. Not needed for `mock`. |
| `AI_MODEL` | empty | Model name for the real AI. Empty means `gemini-3.5-flash-lite`. |
| `AI_TIMEOUT_SECONDS` | `4` | How long to wait for the AI. Keep it well below 8, because Unity stops waiting after 8 seconds, and starting up and the internet also take time. |
| `RATE_LIMIT_PER_MINUTE` | `10` | Hint requests allowed per minute from one IP address. Approximate on Vercel, see [Online server](#online-server-vercel). |
| `ALLOWED_ORIGINS` | empty | Web addresses allowed to call the server. Only needed if the game runs in a browser. Separate with commas. |
| `MOCK_MODE` | `normal` | Makes the mock AI fail on purpose: `normal`, `error`, `slow`, `empty`, or `long`. |

The server also reads `VERCEL` and `RENDER`. The host sets them by itself. Do not set them on your own computer.

**Never put a real key in `.env.example`, in the code, or on GitHub.** The `.env` file is ignored by Git.

## Endpoints

### GET /health

Tells you if the server is running. It has no request limit.

### POST /v1/hint

| Field | Required | Rule |
|---|---|---|
| `area` | yes | `mountain`, `jungle`, `shrine`, `cave`, or `gate` |
| `awakening_level` | yes | whole number from 0 to 3 |
| `discovered_clues` | yes, can be `[]` | up to 10 ids, each up to 40 characters: lowercase letters, numbers, underscore |
| `question` | no | up to 200 characters |
| `guide_style` | no | `wise`, `funny`, or `mysterious`. Default `wise` |

The reply has two fields:

| Field | Meaning |
|---|---|
| `hint` | The text to show. At most 200 characters. |
| `source` | `ai` or `fallback`. The mock AI also says `ai`, because it stands in for the real one. |

`/v1/create-island` is not built yet.

## Examples

Start the server first.

### Is the server running?

```bash
curl http://127.0.0.1:8000/health
```

```json
{"status":"ok"}
```

### Get a hint (Mac, Linux, Git Bash)

```bash
curl -X POST http://127.0.0.1:8000/v1/hint \
  -H "Content-Type: application/json" \
  -d '{"area":"shrine","awakening_level":1,"discovered_clues":["journal_clue"],"question":"What should I do?","guide_style":"wise"}'
```

```json
{"hint":"Look where the light touches the stone.","source":"ai"}
```

### Get a hint (Windows PowerShell)

```powershell
$body = '{"area":"shrine","awakening_level":1,"discovered_clues":["journal_clue"],"question":"What should I do?","guide_style":"wise"}'
Invoke-RestMethod http://127.0.0.1:8000/v1/hint -Method Post -ContentType "application/json" -Body $body | ConvertTo-Json -Compress
```

```json
{"hint":"Look where the light touches the stone.","source":"ai"}
```

### Wrong area (status 422)

```bash
curl -X POST http://127.0.0.1:8000/v1/hint \
  -H "Content-Type: application/json" \
  -d '{"area":"beach","awakening_level":1,"discovered_clues":[]}'
```

```json
{"detail":[{"loc":["body","area"],"msg":"Input should be 'mountain', 'jungle', 'shrine', 'cave' or 'gate'","type":"literal_error"}]}
```

### The AI fails (status 200, fallback hint)

Stop the server, set `AI_PROVIDER=mock` and `MOCK_MODE=error` in `.env`, and start it again. Then send the same hint request:

```bash
curl -X POST http://127.0.0.1:8000/v1/hint \
  -H "Content-Type: application/json" \
  -d '{"area":"shrine","awakening_level":1,"discovered_clues":["journal_clue"],"question":"What should I do?","guide_style":"wise"}'
```

```json
{"hint":"The journal remembers what the stones forgot.","source":"fallback"}
```

`MOCK_MODE=slow` gives the same reply after about 4 seconds. Set it back to `normal` when you finish.

### Too many requests (status 429)

Send the hint request 11 times in one minute. Number 11 returns:

```json
{"detail":"Too many requests. Please wait a moment."}
```

## Errors

| Status | Meaning | What to do |
|---|---|---|
| 200 | You have a hint, from the AI or a fallback | Show `hint` |
| 422 | The request breaks a rule. `detail` names the field | Fix the request |
| 429 | Too many requests from this IP address | Wait. The `Retry-After` header gives the seconds |

AI problems are never errors. They return status 200 with `"source":"fallback"`.

Requests that return 422 for a broken rule also count towards the limit. Players on the same Wi-Fi can share one IP address, so raise `RATE_LIMIT_PER_MINUTE` for a group demo.

## Online server (Vercel)

Address: `https://the-lost-explorer-blue.vercel.app`

```bash
curl https://the-lost-explorer-blue.vercel.app/health
```

```json
{"status":"ok"}
```

**Settings.** Set these in the Vercel dashboard, under Environment Variables. Never put them in a file.

| Setting | Value |
|---|---|
| `AI_PROVIDER` | `gemini` |
| `AI_API_KEY` | your key |
| `ALLOWED_ORIGINS` | Only if the game runs in a browser |

- The other settings have good defaults. Leave them out.
- Keep "Enable access to System Environment Variables" switched on. Vercel then sets `VERCEL=1`, which tells the server where to find the player's address.
- After changing a setting, deploy again. The running version keeps the old values.

**Request limit.** The limit is for each player's IP address. On Vercel, the server reads the address from `X-Forwarded-For`. Vercel [overwrites this header](https://vercel.com/docs/headers/request-headers#x-forwarded-for), so a player cannot fake it.

**The limit is approximate.** It is stored in memory, and Vercel can run several copies of the server. Each copy counts alone, so a player can sometimes send more than 10 requests in one minute. The count also starts again when a copy restarts. An exact limit would need a shared database.

**The first request can be slow.** After a quiet time, the first hint took about 4.4 seconds in our tests, and was sometimes a fallback. Later hints usually took 1 to 2 seconds. Calling `/health` first did not help.

### Using Render instead

The server also works behind Render's proxy. There it reads `CF-Connecting-IP` first, then `X-Forwarded-For`. This has only been tested with copied headers. Set `PYTHON_VERSION` to `3.14.7` in the service settings, because Render looks for `.python-version` in the project root and not in `Backend/`.

## For the Unity developer

- Online address: `https://the-lost-explorer-blue.vercel.app`. On your own computer: `http://127.0.0.1:8000`. Keep it in one place, so it is easy to change.
- Set the request timeout to 8 seconds. The server stops waiting for the AI after 4 seconds. Starting up and the internet add some time: the first hint after a quiet time took up to 5 seconds in our tests. Let the player keep moving while the hint loads.
- Show `hint` the same way for `ai` and `fallback`. The player should not notice a difference.
- **Keep a few hints inside the game too.** If there is no internet or the server is off, no reply comes at all. Use them for any failed request, including 429.
- `JsonUtility` turns an empty (`null`) string into `""`. That is fine for `question`, but `guide_style` must be `wise`, `funny`, or `mysterious`, or you get 422.
- Limit the question box to 200 characters.
- Never send the puzzle solution to the server.
- If Unity blocks the `http://` address, look for "Allow downloads over HTTP" in Player Settings.

Example code. It has not been run inside Unity yet, so test it first:

```csharp
using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class HintRequest
{
    public string area;
    public int awakening_level;
    public string[] discovered_clues = new string[0];
    public string question = "";
    public string guide_style = "wise";
}

[Serializable]
public class HintReply
{
    public string hint;
    public string source;
}

public class HintClient : MonoBehaviour
{
    [SerializeField] private string serverUrl = "http://127.0.0.1:8000";

    // Calls onDone with the hint, or with offlineHint if the request fails.
    public IEnumerator GetHint(HintRequest request, string offlineHint, Action<string> onDone)
    {
        byte[] json = Encoding.UTF8.GetBytes(JsonUtility.ToJson(request));
        using (var web = new UnityWebRequest(serverUrl + "/v1/hint", "POST"))
        {
            web.uploadHandler = new UploadHandlerRaw(json);
            web.downloadHandler = new DownloadHandlerBuffer();
            web.SetRequestHeader("Content-Type", "application/json");
            web.timeout = 8;
            yield return web.SendWebRequest();

            bool ok = web.result == UnityWebRequest.Result.Success;
            onDone(ok ? JsonUtility.FromJson<HintReply>(web.downloadHandler.text).hint : offlineHint);
        }
    }
}
```

## Where to change things

| To change | Edit |
|---|---|
| Fallback hints | `data/fallback_hints.json`. Every area needs at least one hint. |
| Prompt text | `app/prompts.py`. Run `verify_live.py` after a change. |
| The connection to Gemini | `app/providers/gemini.py` |
| Reply checks and unsafe words | `app/safety.py` |

Restart the server after editing the hints, and run `pytest`. It checks that every hint follows the same rules as an AI reply.
