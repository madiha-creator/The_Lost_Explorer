using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CharacterController), typeof(GuardianHealth))]
public class GuardianController : MonoBehaviour
{
    [Header("Links")]
    public Transform player;
    public Transform[] patrolPoints;

    [Header("Movement")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3f;
    public float sightRange = 10f;
    public float loseRange = 15f;
    public float attackRange = 2f;

    [Header("Attack")]
    public int damage = 1;
    public float windup = 0.6f;
    public float lateWindup = 1.2f;   // Dodge counter
    public float cooldown = 1.5f;

    [Header("Learning")]
    public float counterTime = 5f;
    public float openTime = 2f;

    [Header("Events (Unity mein jorein)")]
    public UnityEvent<int> onHitPlayer;     // player ki health kam karein
    public UnityEvent<string> onWarning;    // screen par message
    public UnityEvent onAttackStart;        // attack animation
    public UnityEvent onBlock;              // block animation

    private readonly MoveTracker tracker = new MoveTracker();
    private CharacterController body;
    private GuardianHealth health;
    private Vector3 startPosition;

    private PlayerMove countered;
    private float counterLeft, openLeft, cooldownLeft, windupLeft;
    private bool attacking, chasing;
    private int patrolIndex;

    private bool IsCountering => counterLeft > 0f;

    private void Awake()
    {
        body = GetComponent<CharacterController>();
        health = GetComponent<GuardianHealth>();
        startPosition = transform.position;
    }

    private void Update()
    {
        if (health.IsDead || player == null) return;

        cooldownLeft -= Time.deltaTime;
        openLeft -= Time.deltaTime;

        if (IsCountering)
        {
            counterLeft -= Time.deltaTime;
            if (!IsCountering) tracker.Clear();
        }

        if (attacking) { FinishAttack(); return; }

        // Khula guardian ruk jata hai, yeh player ka mauqa hai
        if (openLeft > 0f) { Move(Vector3.zero, 0f); return; }

        float distance = FlatDistance(player.position);
        if (distance <= sightRange) chasing = true;
        if (distance > loseRange) chasing = false;

        if (!chasing) Patrol();
        else if (distance > attackRange)
        {
            bool rush = IsCountering && countered == PlayerMove.Power;
            Move(player.position, rush ? chaseSpeed * 2f : chaseSpeed);
        }
        else
        {
            Move(Vector3.zero, 0f);
            Face(player.position);
            if (cooldownLeft <= 0f)
            {
                bool late = IsCountering && countered == PlayerMove.Dodge;
                StartAttack(late ? lateWindup : windup);
            }
        }
    }

    // Player ka code har kick, dodge ya power par yeh bulaye
    public void RegisterPlayerMove(PlayerMove move)
    {
        if (health.IsDead || !chasing) return;

        if (IsCountering)
        {
            if (move != countered)   // player ne tareeqa badla
            {
                counterLeft = 0f;
                openLeft = openTime;
                attacking = false;
                tracker.Clear();
                onWarning?.Invoke("The guardian is open!");
            }
            return;
        }

        tracker.Record(move);
        if (tracker.TryGetHabit(out PlayerMove habit))
        {
            countered = habit;
            counterLeft = counterTime;
            onWarning?.Invoke("The guardian has learned your " + habit.ToString().ToLower() + "!");
        }
    }

    // Jab player ki kick guardian ko lage
    public void TakeKick(int amount)
    {
        if (health.IsDead) return;
        chasing = true;

        if (IsCountering && countered == PlayerMove.Kick)
        {
            onBlock?.Invoke();
            if (!attacking) StartAttack(windup * 0.5f);   // wapas kick
            return;
        }

        health.TakeDamage(openLeft > 0f ? amount * 2 : amount);
    }

    // Player haar jaye aur cave se restart ho to
    public void ResetGuardian()
    {
        body.enabled = false;
        transform.position = startPosition;
        body.enabled = true;

        health.ResetHealth();
        tracker.Clear();
        counterLeft = openLeft = cooldownLeft = 0f;
        attacking = chasing = false;
    }

    private void StartAttack(float delay)
    {
        attacking = true;
        windupLeft = delay;
        onAttackStart?.Invoke();
    }

    private void FinishAttack()
    {
        Move(Vector3.zero, 0f);
        windupLeft -= Time.deltaTime;
        if (windupLeft > 0f) return;

        attacking = false;
        cooldownLeft = cooldown;
        if (FlatDistance(player.position) <= attackRange) onHitPlayer?.Invoke(damage);
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) { Move(Vector3.zero, 0f); return; }

        Vector3 target = patrolPoints[patrolIndex].position;
        if (FlatDistance(target) < 0.5f) patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        Move(target, patrolSpeed);
    }

    private void Move(Vector3 target, float speed)
    {
        Vector3 direction = Vector3.zero;
        if (speed > 0f)
        {
            direction = target - transform.position;
            direction.y = 0f;
            direction.Normalize();
            Face(target);
        }
        body.SimpleMove(direction * speed);   // gravity khud lagti hai
    }

    private void Face(Vector3 target)
    {
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(direction);
    }

    private float FlatDistance(Vector3 target)
    {
        Vector3 offset = target - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }
}