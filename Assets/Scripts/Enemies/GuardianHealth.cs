using UnityEngine;
using UnityEngine.Events;

public class GuardianHealth : MonoBehaviour
{
    public int maxHealth = 10;
    public UnityEvent onDeath;

    public int Current { get; private set; }
    public bool IsDead => Current <= 0;

    private void Awake() => ResetHealth();

    public void ResetHealth() => Current = maxHealth;

    public void TakeDamage(int amount)
    {
        if (IsDead) return;
        Current = Mathf.Max(0, Current - amount);
        if (IsDead) onDeath?.Invoke();
    }
}