using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>The things on the island that react to the E key, in game order.</summary>
    public enum WorldTarget
    {
        SpiritCage,
        VineBridge,
        Shrine,
        SymbolStone,
        AncientGate
    }

    /// <summary>The small text near an object, and if E does something there.</summary>
    public readonly struct WorldPrompt
    {
        public static readonly WorldPrompt None = new WorldPrompt("", false);

        public WorldPrompt(string text, bool canPress)
        {
            Text = text;
            CanPress = canPress;
        }

        public string Text { get; }
        public bool CanPress { get; }

        /// <summary>True when there is nothing left to do here.</summary>
        public bool IsEmpty => string.IsNullOrEmpty(Text);
    }

    /// <summary>
    /// What E does at each object, and what is still missing there. Plain C#, no Unity code.
    /// It only sets flags. The dialogue, the journal, the HUD and the ending listen to the flags by themselves.
    /// </summary>
    public sealed class WorldRules
    {
        public const float BridgeSeconds = 2f;

        private readonly ProgressState state;
        private readonly Action<string> pressStone;
        private bool bridgeStarted;
        private float bridgeTime;

        /// <summary>pressStone gets the symbol name, for example SymbolPuzzleController.Press.</summary>
        public WorldRules(ProgressState state, Action<string> pressStone)
        {
            this.state = state;
            this.pressStone = pressStone;

            // There is no flag for the bridge. It needs Life, so losing Life means the game was reset.
            state.FlagChanged += (flag, isSet) =>
            {
                if (flag != GameFlag.HasLife || isSet) return;
                bridgeStarted = false;
                bridgeTime = 0f;
            };
        }

        /// <summary>From 0 (hidden) to 1 (ready).</summary>
        public float BridgeGrowth => Math.Min(1f, bridgeTime / BridgeSeconds);

        public bool IsBridgeReady => BridgeGrowth >= 1f;

        /// <summary>Call this every frame with the game time. It grows the bridge.</summary>
        public void Tick(float seconds)
        {
            if (bridgeStarted && !IsBridgeReady) bridgeTime += seconds;
        }

        /// <summary>The symbol is only needed for a stone.</summary>
        public WorldPrompt PromptFor(WorldTarget target, string symbol = "")
        {
            switch (target)
            {
                case WorldTarget.SpiritCage:
                    return state.Has(GameFlag.BirdFreed) ? WorldPrompt.None : Ready("free the spirit bird");

                case WorldTarget.VineBridge:
                    if (IsBridgeReady) return WorldPrompt.None;
                    if (bridgeStarted) return new WorldPrompt("The vine bridge is growing...", false);
                    return ReadyOrLocked("grow the vine bridge", "The vine bridge cannot grow yet", MissingForBridge());

                case WorldTarget.Shrine:
                    if (state.Has(GameFlag.HasLight)) return WorldPrompt.None;
                    return ReadyOrLocked("open the Shrine", "The Shrine is locked", MissingForShrine());

                case WorldTarget.SymbolStone:
                    if (state.Has(GameFlag.PuzzleSolved)) return WorldPrompt.None;
                    return ReadyOrLocked("touch the " + symbol + " stone", "The symbol stones are locked", MissingForStones());

                case WorldTarget.AncientGate:
                    if (state.Has(GameFlag.GateOpened)) return WorldPrompt.None;
                    return ReadyOrLocked("open the Ancient Gate", "The Ancient Gate is locked", MissingForGate());

                default:
                    throw new ArgumentOutOfRangeException(nameof(target));
            }
        }

        /// <summary>The player pressed E here. False, and no change, when it is locked or already done.</summary>
        public bool Interact(WorldTarget target, string symbol = "")
        {
            if (!PromptFor(target, symbol).CanPress) return false;

            switch (target)
            {
                case WorldTarget.SpiritCage:
                    state.Set(GameFlag.BirdFreed);
                    state.Set(GameFlag.HasLife);
                    state.Set(GameFlag.HasRoyalKey);
                    break;
                case WorldTarget.VineBridge:
                    bridgeStarted = true;
                    break;
                case WorldTarget.Shrine:
                    state.Set(GameFlag.HasLight);
                    break;
                case WorldTarget.SymbolStone:
                    pressStone(symbol); // The puzzle itself sets PuzzleSolved and HasCrest.
                    break;
                case WorldTarget.AncientGate:
                    state.Set(GameFlag.GateOpened);
                    break;
            }
            return true;
        }

        private List<string> MissingForBridge()
        {
            var missing = new List<string>();
            if (!state.Has(GameFlag.HasLife)) missing.Add("the power of Life");
            return missing;
        }

        private List<string> MissingForShrine()
        {
            var missing = new List<string>();
            if (!state.CanOpenShrine) missing.Add("the Royal Key");
            if (!IsBridgeReady) missing.Add("the vine bridge");
            return missing;
        }

        private List<string> MissingForStones()
        {
            var missing = new List<string>();
            if (!state.Has(GameFlag.HasLight)) missing.Add("the power of Light");
            return missing;
        }

        private List<string> MissingForGate()
        {
            var missing = new List<string>();
            if (state.CanOpenGate) return missing;
            if (!state.Has(GameFlag.HasCrest)) missing.Add("the King's Crest");
            if (!state.Has(GameFlag.HasLife)) missing.Add("the power of Life");
            if (!state.Has(GameFlag.HasLight)) missing.Add("the power of Light");
            if (!state.Has(GameFlag.GuardianBeaten)) missing.Add("a win against the Echo Guardian");
            return missing;
        }

        private static WorldPrompt Ready(string action) => new WorldPrompt("Press E to " + action, true);

        private static WorldPrompt ReadyOrLocked(string action, string locked, List<string> missing) =>
            missing.Count == 0
                ? Ready(action)
                : new WorldPrompt(locked + ". Missing: " + string.Join(", ", missing) + ".", false);
    }
}
