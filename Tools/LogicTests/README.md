# Logic tests

These tests check the game logic without Unity. They need the .NET SDK 11 and internet the first time.

Run these from the main project folder:

```
dotnet test Tools/LogicTests/Offline
dotnet test Tools/LogicTests/Live
```

- **Offline** never uses the internet to run its tests. Run it after every change.
- **Live** sends 3 requests to the online server, and one of them uses the real AI. Run it only when you need it. To use another server, set `LIVE_SERVER_URL`.
- **Logic** links the plain C# files from `Assets/Scripts` and `Assets/Screens`. If you add a plain C# file there, add it to `Logic/Logic.csproj` too.

If the terminal does not know `dotnet`, close it and open it again. If that does not help, use `& "C:\Program Files\dotnet\dotnet.exe"` in PowerShell.
