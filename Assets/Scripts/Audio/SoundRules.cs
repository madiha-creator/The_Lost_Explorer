using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>The sounds of the Island scene.</summary>
    public enum GameSound
    {
        Footstep,
        Kick,
        Dodge,
        PlayerHit,
        BirdFree,
        BridgeGrow,
        StoneTouch,
        PuzzleSolved,
        GuardianStep,
        GuardianAttack,
        GuardianFall,
        GateOpen,
        JungleLoop
    }

    /// <summary>Which sound plays when, and how loud. Plain C#, no Unity code.</summary>
    public static class SoundRules
    {
        /// <summary>The folder inside Assets/Audio/Resources.</summary>
        public const string Folder = "Sounds/";

        // In metres between the player and the guardian.
        public const float FullVolumeDistance = 3f;
        public const float SilentDistance = 18f;

        // The file name, and how loud it plays from 0 to 1. The files are not equally loud, so the numbers make
        // the guardian the loudest and the footsteps and the jungle the quietest. After you change a file,
        // measure it again and update SoundTests.
        private static readonly Dictionary<GameSound, (string File, float Level)> Sounds =
            new Dictionary<GameSound, (string File, float Level)>
            {
                { GameSound.Footstep, ("footstep", 1f) },
                { GameSound.Kick, ("kick", 0.4f) },
                { GameSound.Dodge, ("dodge", 0.35f) },
                { GameSound.PlayerHit, ("player_hit", 0.8f) },
                { GameSound.BirdFree, ("bird_free", 1f) },
                { GameSound.BridgeGrow, ("bridge_grow", 1f) },
                { GameSound.StoneTouch, ("stone_touch", 1f) },
                { GameSound.PuzzleSolved, ("puzzle_solved", 0.7f) },
                { GameSound.GuardianStep, ("guardian_step", 0.5f) },
                { GameSound.GuardianAttack, ("guardian_attack", 1f) },
                { GameSound.GuardianFall, ("guardian_fall", 1f) },
                { GameSound.GateOpen, ("gate_open", 1f) },
                { GameSound.JungleLoop, ("jungle_loop", 1f) }
            };

        public static string FileName(GameSound sound) => Sounds[sound].File;

        public static float Level(GameSound sound) => Sounds[sound].Level;

        /// <summary>True: the music slider. False: the sound effects slider.</summary>
        public static bool IsMusic(GameSound sound) => sound == GameSound.JungleLoop;

        /// <summary>
        /// True for the steps, the kick, the dodge and the guardian. They stop when a screen opens, and do not start
        /// while it is open. Not for PlayerHit: the last hit also opens the Game Over screen, and must be heard.
        /// </summary>
        public static bool StopsForScreens(GameSound sound)
        {
            switch (sound)
            {
                case GameSound.Footstep:
                case GameSound.Kick:
                case GameSound.Dodge:
                case GameSound.GuardianStep:
                case GameSound.GuardianAttack:
                case GameSound.GuardianFall:
                    return true;
                default:
                    return false;
            }
        }

        public static bool CanStart(GameSound sound, bool screenOpen) => !screenOpen || !StopsForScreens(sound);

        /// <summary>Null when this flag has no sound, or when a reset cleared it.</summary>
        public static GameSound? ForFlag(GameFlag flag, bool isSet)
        {
            if (!isSet) return null;
            switch (flag)
            {
                case GameFlag.BirdFreed: return GameSound.BirdFree;
                case GameFlag.PuzzleSolved: return GameSound.PuzzleSolved;
                case GameFlag.GateOpened: return GameSound.GateOpen;
                default: return null;
            }
        }

        /// <summary>A correct stone sends 1 or more. A reset sends 0, and nobody touched a stone then.</summary>
        public static bool IsStoneTouch(int correct) => correct > 0;

        /// <summary>1 near the guardian, 0 far away.</summary>
        public static float Nearness(float metres) =>
            Clamp01((SilentDistance - metres) / (SilentDistance - FullVolumeDistance));

        /// <summary>The volume for the audio source. "slider" is the saved volume of the player.</summary>
        public static float Volume(GameSound sound, float slider, float nearness = 1f) =>
            Clamp01(slider) * Level(sound) * Clamp01(nearness);

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));
    }
}
