using System.Collections.Generic;
using LostExplorer.Island;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LostExplorer
{
    /// <summary>
    /// Connects the objects of the island to the progress. E uses the nearest object.
    /// The rules are in WorldRules. "Screens > Island > Add Gameplay" adds this and fills the fields.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldController : MonoBehaviour
    {
        private const float MessageSeconds = 2.5f;

        [Header("Objects in the Island scene")]
        [SerializeField] private GameObject spiritCage;
        [SerializeField] private GameObject royalKey;
        [SerializeField] private GameObject vineBridge;
        [SerializeField] private GameObject shrine;
        [SerializeField] private GameObject symbolStones;
        [SerializeField] private GameObject kingsCrest;
        [SerializeField] private GameObject ancientGate;

        [Tooltip("How near the player must be, in metres from the edge of the object.")]
        [SerializeField] private float reach = 2f;

        private readonly List<WorldPlace> places = new List<WorldPlace>();
        private SymbolPuzzleController puzzle;
        private Transform player;
        private WorldRules rules;
        private GameObject bird;
        private GameObject portal;
        private Vector3 bridgeScale;
        private PromptPanel panel;
        private string message = "";
        private float messageLeft;

        /// <summary>Null when this scene has no ProgressManager.</summary>
        public ProgressState State { get; private set; }

        public GameObject VineBridge => vineBridge;

        public bool IsBridgeReady => rules != null && rules.IsBridgeReady;

        /// <summary>Shown when the player is not near an object. Empty shows nothing.</summary>
        public string IdleText { get; set; } = "";

        /// <summary>Shows this text for a short time.</summary>
        public void ShowMessage(string text)
        {
            message = text;
            messageLeft = MessageSeconds;
        }

        private void Awake()
        {
            var progress = FindAnyObjectByType<ProgressManager>();
            var explorer = FindAnyObjectByType<IslandPlayerController>();
            puzzle = FindAnyObjectByType<SymbolPuzzleController>();
            if (progress == null || explorer == null || puzzle == null)
            {
                Debug.LogError("[World] This scene needs a ProgressManager, a SymbolPuzzleController and a Player. "
                    + "Click Screens > Island > Add Gameplay.", this);
                enabled = false;
                return;
            }

            State = progress.State;
            player = explorer.transform;
            rules = new WorldRules(State, puzzle.Press);

            CheckModel(royalKey, "Royal Key");
            CheckModel(kingsCrest, "Kings Crest");
            AddPlace(spiritCage, "Spirit Cage", WorldTarget.SpiritCage);
            AddPlace(vineBridge, "Vine Bridge", WorldTarget.VineBridge);
            AddPlace(shrine, "Shrine", WorldTarget.Shrine);
            AddPlace(ancientGate, "Ancient Gate", WorldTarget.AncientGate);
            AddStones();

            bird = ModelParts.Find(spiritCage, ModelNames.Bird);
            portal = ModelParts.Find(ancientGate, ModelNames.Portal);
            if (vineBridge != null) bridgeScale = vineBridge.transform.localScale;
            RefreshModels();
        }

        private void OnEnable()
        {
            panel = new PromptPanel();
            puzzle.onProgressed.AddListener(OnCorrectStone);
            puzzle.onFailed.AddListener(OnWrongStone);
        }

        private void OnDisable()
        {
            panel?.Remove();
            panel = null;
            if (puzzle == null) return;
            puzzle.onProgressed.RemoveListener(OnCorrectStone);
            puzzle.onFailed.RemoveListener(OnWrongStone);
        }

        private void Update()
        {
            rules.Tick(Time.deltaTime);

            Vector3 position = player.position;
            WorldPlace near = WorldPlace.Nearest(places, position.x, position.z, reach,
                place => !rules.PromptFor(place.Target, place.Symbol).IsEmpty);

            // IsBusy, so a key that closes a screen does not also use an object.
            if (near != null && !UiLock.IsBusy
                && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                rules.Interact(near.Target, near.Symbol);

            RefreshModels();
            RefreshPrompt(near);
        }

        private void RefreshPrompt(WorldPlace near)
        {
            if (UiLock.IsBusy) // Also when E just opened a dialogue.
            {
                panel.Show("");
                return;
            }
            string text = near == null ? IdleText : rules.PromptFor(near.Target, near.Symbol).Text;
            if (messageLeft > 0f)
            {
                messageLeft -= Time.deltaTime;
                // Above the prompt, so the player still sees which stone is next to them.
                text = text.Length > 0 ? message + "\n" + text : message;
            }
            panel.Show(text);
        }

        // Always from the flags, so this is also right after a reset.
        private void RefreshModels()
        {
            SetShown(bird, !State.Has(GameFlag.BirdFreed));
            SetShown(royalKey, State.Has(GameFlag.HasRoyalKey));
            SetShown(kingsCrest, State.Has(GameFlag.PuzzleSolved));
            SetShown(portal, State.Has(GameFlag.GateOpened));

            float growth = rules.BridgeGrowth;
            SetShown(vineBridge, growth > 0f);
            if (vineBridge == null || growth <= 0f) return;
            // From the middle to both sides.
            float size = Mathf.SmoothStep(0f, 1f, growth);
            float thickness = Mathf.Lerp(0.3f, 1f, size);
            vineBridge.transform.localScale = Vector3.Scale(bridgeScale, new Vector3(size, thickness, thickness));
        }

        private void AddStones()
        {
            if (!CheckModel(symbolStones, "Symbol Stones")) return;
            foreach (KeyValuePair<string, string> symbol in ModelNames.Symbols)
            {
                GameObject part = ModelParts.Find(symbolStones, symbol.Value);
                if (part != null) AddPlace(part, symbol.Value, WorldTarget.SymbolStone, symbol.Key);
            }
        }

        private void AddPlace(GameObject model, string modelName, WorldTarget target, string symbol = "")
        {
            if (!CheckModel(model, modelName)) return;
            WorldPlace place = ModelParts.Measure(model, target, symbol);
            if (place != null) places.Add(place);
        }

        private bool CheckModel(GameObject model, string modelName)
        {
            if (model != null) return true;
            Debug.LogError("[World] The object \"" + modelName + "\" is missing. Put it back in the Island scene, "
                + "then click Screens > Island > Add Gameplay.", this);
            return false;
        }

        private static void SetShown(GameObject model, bool shown)
        {
            if (model != null && model.activeSelf != shown) model.SetActive(shown);
        }

        private void OnCorrectStone(int correct)
        {
            string text = SymbolStones.CorrectStone(correct);
            if (text.Length > 0) ShowMessage(text);
            else messageLeft = 0f;
        }

        private void OnWrongStone() => ShowMessage(SymbolStones.WrongStone);
    }
}
