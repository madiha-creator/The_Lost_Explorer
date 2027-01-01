using LostExplorer.Island;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>Connects the Echo Guardian to the player, the screens and the progress.</summary>
    [RequireComponent(typeof(GuardianController), typeof(GuardianHealth))]
    public sealed class GuardianFight : MonoBehaviour
    {
        [SerializeField] private Transform model;
        [SerializeField] private float kickRange = 2.4f;
        [SerializeField] private float actionDelay = 0.5f;
        [Tooltip("Keep this above the guardian's sight range.")]
        [SerializeField] private float retryDistance = 12f;
        [SerializeField] private float messageSeconds = 2.5f;

        private GuardianController controller;
        private GuardianHealth health;
        private CharacterController body;
        private GameOverController gameOver;
        private Vector3 startPosition;
        private Text message;
        private float messageLeft, nextAction;

        public void Setup(Transform newModel) => model = newModel;

        private void Awake()
        {
            controller = GetComponent<GuardianController>();
            health = GetComponent<GuardianHealth>();
            body = GetComponent<CharacterController>();
            startPosition = transform.position;

            if (controller.player == null)
            {
                var found = FindAnyObjectByType<IslandPlayerController>();
                if (found != null) controller.player = found.transform;
            }

            var canvas = WoodStyle.MakeCanvas("GuardianCanvas", 20);
            message = WoodStyle.MakeText(canvas.transform, "", 40, new Vector2(0.2f, 0.66f), new Vector2(0.8f, 0.76f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            message.raycastTarget = false;
        }

        private void OnEnable()
        {
            controller.onWarning.AddListener(ShowMessage);
            health.onDeath.AddListener(OnBeaten);
            gameOver = FindAnyObjectByType<GameOverController>();
            if (gameOver != null) gameOver.TryAgain += OnTryAgain;
        }

        private void OnDisable()
        {
            controller.onWarning.RemoveListener(ShowMessage);
            health.onDeath.RemoveListener(OnBeaten);
            if (gameOver != null) gameOver.TryAgain -= OnTryAgain;
        }

        private void Update()
        {
            controller.enabled = !UiLock.IsLocked;

            if (messageLeft > 0f)
            {
                messageLeft -= Time.deltaTime;
                if (messageLeft <= 0f) message.text = "";
            }

            if (!UiLock.IsBusy) ReadPlayer();
        }

        // The same keys as the player: J or left click kicks, Space dodges.
        private void ReadPlayer()
        {
            if (health.IsDead || controller.player == null || Time.time < nextAction) return;

            var kb = Keyboard.current;
            var mouse = Mouse.current;
            bool kick = (kb != null && kb.jKey.wasPressedThisFrame) ||
                        (mouse != null && mouse.leftButton.wasPressedThisFrame);
            bool dodge = kb != null && kb.spaceKey.wasPressedThisFrame;
            if (!kick && !dodge) return;

            nextAction = Time.time + actionDelay;

            if (dodge)
            {
                controller.RegisterPlayerMove(PlayerMove.Dodge);
                return;
            }

            Vector3 offset = controller.player.position - transform.position;
            offset.y = 0f;
            // The kick lands first, so the third kick still hurts before the guardian learns it.
            if (offset.magnitude <= kickRange) controller.TakeKick(1);
            controller.RegisterPlayerMove(PlayerMove.Kick);
        }

        private void ShowMessage(string text)
        {
            message.text = text;
            messageLeft = messageSeconds;
        }

        private void OnBeaten()
        {
            var progress = FindAnyObjectByType<ProgressManager>();
            if (progress != null) progress.State.Set(GameFlag.GuardianBeaten);
            else Debug.LogError("[Guardian] There is no ProgressManager in the scene.", this);

            body.enabled = false;
            if (model != null) model.gameObject.SetActive(false);
            ShowMessage("The Echo Guardian is beaten!");
        }

        private void OnTryAgain()
        {
            if (!health.IsDead) controller.ResetGuardian();
            if (controller.player != null)
                controller.player.position = startPosition + Vector3.back * retryDistance;
        }
    }
}
