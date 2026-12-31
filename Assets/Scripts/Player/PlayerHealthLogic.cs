using System;

namespace LostExplorer
{
    /// <summary>
    /// The health rules of the player. Plain C#, no Unity code.
    /// "now" is the game time in seconds. "locked" is true while a screen is open.
    /// </summary>
    public sealed class PlayerHealthLogic
    {
        public const int Max = 5;
        public const float HurtSeconds = 1f;
        public const float DodgeSeconds = 0.5f;
        /// <summary>From the start of one protecting dodge to the start of the next.</summary>
        public const float DodgeWaitSeconds = 1f;

        private float hurtUntil;
        private float dodgeUntil;
        private float nextDodge;

        public int Current { get; private set; } = Max;
        public bool IsDead => Current == 0;

        /// <summary>True when the player lost health. At zero this is never true again until Reset.</summary>
        public bool TakeDamage(int amount, float now, bool locked)
        {
            if (amount <= 0 || locked || IsDead || now < hurtUntil || now < dodgeUntil) return false;
            Current = Math.Max(0, Current - amount);
            hurtUntil = now + HurtSeconds;
            return true;
        }

        /// <summary>True when this dodge protects. A dodge that comes too early does not start the wait again.</summary>
        public bool Dodge(float now, bool locked)
        {
            if (locked || IsDead || now < nextDodge) return false;
            dodgeUntil = now + DodgeSeconds;
            nextDodge = now + DodgeWaitSeconds;
            return true;
        }

        /// <summary>Full health, and nothing is left of the last hit or dodge.</summary>
        public void Reset()
        {
            Current = Max;
            hurtUntil = dodgeUntil = nextDodge = 0f;
        }
    }
}
