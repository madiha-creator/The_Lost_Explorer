using System;
using System.Collections.Generic;
using LostExplorer.Island;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace LostExplorer
{
    /// <summary>
    /// Plays the sounds of the Island scene. Do not put this in a scene: it creates itself when the Island opens,
    /// and it goes away with the scene. It only listens to the other scripts. The rules are in SoundRules.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameSounds : MonoBehaviour
    {
        private readonly Dictionary<GameSound, AudioSource> sources = new Dictionary<GameSound, AudioSource>();
        private readonly StepRules playerSteps = new StepRules(1.9f, 0.2f);
        private readonly StepRules guardianSteps = new StepRules(1.3f, 0.35f);

        private ProgressState state;
        private SymbolPuzzleController puzzle;
        private WorldController world;
        private PlayerHealth playerHealth;
        private IslandPlayerController player;
        private GuardianController guardian;
        private GuardianHealth guardianHealth;
        private Vector3 lastPlayerPosition;
        private Vector3 lastGuardianPosition;
        private bool bridgeShown;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void WaitForIsland()
        {
            // First removed, because "Reload Domain" can be off in the Enter Play Mode settings.
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != SceneNames.Island) return;
            var go = new GameObject("GameSounds");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.AddComponent<GameSounds>();
        }

        private void Awake()
        {
            foreach (GameSound sound in Enum.GetValues(typeof(GameSound)))
            {
                string file = SoundRules.FileName(sound);
                var clip = Resources.Load<AudioClip>(SoundRules.Folder + file);
                if (clip == null)
                {
                    Debug.LogWarning("[Sound] Assets/Audio/Resources/" + SoundRules.Folder + file
                        + ".mp3 is missing. The game goes on without this sound.", this);
                    continue;
                }
                clip.LoadAudioData(); // Now, so the first kick is not late.

                // One source for each sound, so each has its own volume.
                var source = gameObject.AddComponent<AudioSource>();
                source.clip = clip;
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                sources.Add(sound, source);
            }
        }

        // The scene is loaded, so the Awake of the other scripts already ran.
        private void OnEnable()
        {
            var progress = FindAnyObjectByType<ProgressManager>();
            state = progress != null ? progress.State : null;
            puzzle = FindAnyObjectByType<SymbolPuzzleController>();
            world = FindAnyObjectByType<WorldController>();
            playerHealth = FindAnyObjectByType<PlayerHealth>();
            player = FindAnyObjectByType<IslandPlayerController>();
            // Also a guardian that is switched on later.
            guardian = FindAnyObjectByType<GuardianController>(FindObjectsInactive.Include);
            guardianHealth = guardian != null ? guardian.GetComponent<GuardianHealth>() : null;

            if (state != null) state.FlagChanged += OnFlagChanged;
            if (playerHealth != null) playerHealth.Hurt += OnPlayerHurt;
            if (puzzle != null)
            {
                puzzle.onProgressed.AddListener(OnCorrectStone);
                puzzle.onFailed.AddListener(OnWrongStone);
            }
            if (guardian != null) guardian.onAttackStart?.AddListener(OnGuardianAttack);
            if (guardianHealth != null) guardianHealth.onDeath?.AddListener(OnGuardianFall);

            if (player != null) lastPlayerPosition = player.transform.position;
            if (guardian != null) lastGuardianPosition = guardian.transform.position;
            bridgeShown = IsBridgeShown();
            UpdateVolumes();
            StartJungle();
        }

        private void OnDisable()
        {
            if (state != null) state.FlagChanged -= OnFlagChanged;
            if (playerHealth != null) playerHealth.Hurt -= OnPlayerHurt;
            if (puzzle != null)
            {
                puzzle.onProgressed.RemoveListener(OnCorrectStone);
                puzzle.onFailed.RemoveListener(OnWrongStone);
            }
            if (guardian != null) guardian.onAttackStart?.RemoveListener(OnGuardianAttack);
            if (guardianHealth != null) guardianHealth.onDeath?.RemoveListener(OnGuardianFall);

            foreach (AudioSource source in sources.Values)
                if (source != null) source.Stop();
        }

        // After the movement of this frame, and before UiLock ends the frame.
        private void LateUpdate()
        {
            UpdateVolumes(); // Every frame, also while time stands still, so the sliders work at once.
            if (UiLock.IsLocked) StopForScreen();
            WakeJungle();

            ListenToPlayer();
            ListenToGuardian();
            ListenToBridge();
        }

        private void ListenToPlayer()
        {
            if (player == null) return;
            // IsBusy, so the Space that closes a dialogue is not also a dodge.
            bool canMove = player.isActiveAndEnabled && !UiLock.IsBusy;

            if (canMove && PlayerKeys.KickPressed) Play(GameSound.Kick);
            if (canMove && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) Play(GameSound.Dodge);

            float metres = Walked(player.transform, ref lastPlayerPosition);
            if (playerSteps.Tick(metres, Time.deltaTime, !canMove)) Play(GameSound.Footstep);
        }

        private void ListenToGuardian()
        {
            if (guardian == null) return;
            float metres = Walked(guardian.transform, ref lastGuardianPosition);
            if (guardianSteps.Tick(metres, Time.deltaTime, UiLock.IsLocked)) Play(GameSound.GuardianStep);
        }

        // WorldController shows the bridge in the moment in which it starts to grow.
        private void ListenToBridge()
        {
            bool shown = IsBridgeShown();
            if (shown && !bridgeShown) Play(GameSound.BridgeGrow);
            bridgeShown = shown;
        }

        private bool IsBridgeShown() => world != null && world.VineBridge != null && world.VineBridge.activeSelf;

        private void OnFlagChanged(GameFlag flag, bool isSet)
        {
            GameSound? sound = SoundRules.ForFlag(flag, isSet);
            if (sound.HasValue) Play(sound.Value);
        }

        private void OnCorrectStone(int correct)
        {
            if (SoundRules.IsStoneTouch(correct)) Play(GameSound.StoneTouch);
        }

        private void OnWrongStone() => Play(GameSound.StoneTouch);
        private void OnPlayerHurt() => Play(GameSound.PlayerHit);
        private void OnGuardianAttack() => Play(GameSound.GuardianAttack);
        private void OnGuardianFall() => Play(GameSound.GuardianFall);

        private void Play(GameSound sound)
        {
            if (!SoundRules.CanStart(sound, UiLock.IsLocked)) return;
            // OneShot, so a fast second step does not cut off the first one.
            if (sources.TryGetValue(sound, out AudioSource source)) source.PlayOneShot(source.clip);
        }

        private void StopForScreen()
        {
            foreach (KeyValuePair<GameSound, AudioSource> pair in sources)
                if (SoundRules.StopsForScreens(pair.Key)) pair.Value.Stop();
        }

        private void UpdateVolumes()
        {
            float music = PlayerPrefs.GetFloat(VolumeKeys.Music, VolumeKeys.MusicDefault);
            float effects = PlayerPrefs.GetFloat(VolumeKeys.Sfx, VolumeKeys.SfxDefault);
            foreach (KeyValuePair<GameSound, AudioSource> pair in sources)
            {
                float nearness = pair.Key == GameSound.GuardianStep ? GuardianNearness() : 1f;
                pair.Value.volume = SoundRules.Volume(pair.Key, SoundRules.IsMusic(pair.Key) ? music : effects, nearness);
            }
        }

        private float GuardianNearness()
        {
            if (player == null || guardian == null) return 0f;
            return SoundRules.Nearness(FlatDistance(player.transform.position, guardian.transform.position));
        }

        private void StartJungle()
        {
            if (!sources.TryGetValue(GameSound.JungleLoop, out AudioSource jungle)) return;
            jungle.loop = true;
            jungle.Play();
        }

        // A browser allows sound only after the first key or click. If the loop still stands at its beginning then,
        // it did not really start, so start it again.
        private void WakeJungle()
        {
            bool pressed = (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
            if (pressed && sources.TryGetValue(GameSound.JungleLoop, out AudioSource jungle) && jungle.timeSamples == 0)
                StartJungle();
        }

        private static float Walked(Transform walker, ref Vector3 last)
        {
            float metres = FlatDistance(walker.position, last);
            last = walker.position;
            return metres;
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
