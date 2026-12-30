using UnityEngine;
using UnityEngine.InputSystem;

namespace LostExplorer
{
    /// <summary>
    /// Plays the explorer's animations. It reads the player's movement, so the movement code does not change.
    /// Left click kicks and Space dodges. Combat code can call Kick, Dodge and Hit.
    /// </summary>
    public sealed class ExplorerAnimator : MonoBehaviour
    {
        // The ground speed of each clip, in metres per second.
        public const float WalkClipSpeed = 1.75f;
        public const float RunClipSpeed = 3.9f;

        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int RateId = Animator.StringToHash("Rate");
        private static readonly int KickId = Animator.StringToHash("Kick");
        private static readonly int DodgeId = Animator.StringToHash("Dodge");
        private static readonly int HitId = Animator.StringToHash("Hit");

        [SerializeField] private Animator animator;
        [Tooltip("The explorer model inside the player.")]
        [SerializeField] private Transform model;
        [Tooltip("Off: only other scripts start the kick and the dodge.")]
        [SerializeField] private bool readInput = true;

        private Vector3 modelPosition;
        private Quaternion modelRotation;
        private Vector3 lastPosition;
        private float speed;

        public void Setup(Animator newAnimator, Transform newModel)
        {
            animator = newAnimator;
            model = newModel;
        }

        public void Kick() => Play(KickId);
        public void Dodge() => Play(DodgeId);
        public void Hit() => Play(HitId);

        private void Awake()
        {
            if (animator == null || model == null)
            {
                Debug.LogError("[Explorer] Run Tools > Lost Explorer > Set Up Explorer Animations.", this);
                enabled = false;
                return;
            }
            modelPosition = model.localPosition;
            modelRotation = model.localRotation;
            lastPosition = transform.position;
        }

        private void Update()
        {
            if (!readInput) return;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Kick();
            if (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame) Kick();
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) Dodge();
            if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame) Hit();
        }

        private void LateUpdate()
        {
            // The placeholder motion in IslandPlayerController moves the model. The real animations replace it.
            model.localPosition = modelPosition;
            model.localRotation = modelRotation;

            if (Time.deltaTime <= 0f) return;
            Vector3 moved = transform.position - lastPosition;
            lastPosition = transform.position;
            moved.y = 0f;
            speed = Mathf.Lerp(speed, moved.magnitude / Time.deltaTime, 1f - Mathf.Exp(-12f * Time.deltaTime));

            animator.SetFloat(SpeedId, speed);
            // Faster than the run clip: play it faster, so the feet slide less.
            animator.SetFloat(RateId, Mathf.Clamp(speed / RunClipSpeed, 1f, 1.6f));
        }

        private void Play(int trigger)
        {
            if (animator != null && isActiveAndEnabled) animator.SetTrigger(trigger);
        }
    }
}
