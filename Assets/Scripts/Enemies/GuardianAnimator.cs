using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// Plays the Echo Guardian's animations. It listens to GuardianController and GuardianHealth,
    /// so the guardian code does not change and no other script has to set the animator.
    /// </summary>
    public sealed class GuardianAnimator : MonoBehaviour
    {
        // The ground speed of the walk clip, in metres per second.
        public const float WalkClipSpeed = 1.3f;

        /// <summary>The attack clips. The setup menu uses the same order for the Style number.</summary>
        public static readonly string[] AttackClips = { "Attack", "AttackLeft", "AttackRight", "AttackUp" };

        private static readonly int SpeedId = Animator.StringToHash("Speed");
        private static readonly int RateId = Animator.StringToHash("Rate");
        private static readonly int AttackId = Animator.StringToHash("Attack");
        private static readonly int StyleId = Animator.StringToHash("Style");
        private static readonly int BlockId = Animator.StringToHash("Block");
        private static readonly int DieId = Animator.StringToHash("Die");
        private static readonly int MoveId = Animator.StringToHash("Move");

        [SerializeField] private Animator animator;

        private GuardianController guardian;
        private GuardianHealth health;
        private Vector3 lastPosition;
        private float speed;
        private int blockFrame = -1;
        private int lastStyle;
        private bool fallen;

        public void Setup(Animator newAnimator) => animator = newAnimator;

        private void Awake()
        {
            guardian = GetComponent<GuardianController>();
            health = GetComponent<GuardianHealth>();
            lastPosition = transform.position;
            if (animator != null && guardian != null && health != null) return;

            Debug.LogError("[Guardian] Run Tools > Lost Explorer > Set Up Guardian Animations.", this);
            enabled = false;
        }

        private void OnEnable()
        {
            if (guardian == null || health == null) return;
            guardian.onAttackStart?.AddListener(Attack);
            guardian.onBlock?.AddListener(Block);
            health.onDeath?.AddListener(Die);
        }

        private void OnDisable()
        {
            if (guardian == null || health == null) return;
            guardian.onAttackStart?.RemoveListener(Attack);
            guardian.onBlock?.RemoveListener(Block);
            health.onDeath?.RemoveListener(Die);
        }

        private void LateUpdate()
        {
            // ResetGuardian gives the health back: stand up again.
            if (fallen && !health.IsDead)
            {
                fallen = false;
                ClearTriggers();
                animator.Play(MoveId, 0, 0f);
            }

            if (Time.deltaTime <= 0f) return;
            Vector3 moved = transform.position - lastPosition;
            lastPosition = transform.position;
            moved.y = 0f;
            speed = Mathf.Lerp(speed, moved.magnitude / Time.deltaTime, 1f - Mathf.Exp(-8f * Time.deltaTime));

            animator.SetFloat(SpeedId, speed);
            // Faster than the walk clip: play it faster, so the feet slide less.
            animator.SetFloat(RateId, Mathf.Clamp(speed / WalkClipSpeed, 1f, 2.3f));
        }

        private void Attack()
        {
            // A block starts a counter attack in the same frame. Show the block.
            if (blockFrame == Time.frameCount) return;

            // A random attack, but never the same one twice in a row.
            lastStyle = (lastStyle + Random.Range(1, AttackClips.Length)) % AttackClips.Length;
            animator.SetInteger(StyleId, lastStyle);
            animator.SetTrigger(AttackId);
        }

        private void Block()
        {
            blockFrame = Time.frameCount;
            animator.SetTrigger(BlockId);
        }

        private void Die()
        {
            fallen = true;
            ClearTriggers();
            animator.SetTrigger(DieId);
        }

        private void ClearTriggers()
        {
            animator.ResetTrigger(AttackId);
            animator.ResetTrigger(BlockId);
            animator.ResetTrigger(DieId);
        }
    }
}
