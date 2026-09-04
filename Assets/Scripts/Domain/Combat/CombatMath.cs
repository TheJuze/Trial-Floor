using System;

namespace Game.Domain.Combat
{
    /// <summary>Pure combat formulas. No references to Character/Party/RunState - takes plain
    /// numbers in, returns plain numbers out, so it's trivially unit-testable and reusable for
    /// both real combat and any offline/AFK-progress simulation.</summary>
    public static class CombatMath
    {
        private const float MinDamageFraction = 0.05f;

        public static float CalculateDamage(float attackPower, float defense, float multiplier = 1f)
        {
            var raw = attackPower * multiplier;
            var mitigated = raw - defense;
            var floor = raw * MinDamageFraction;
            return Math.Max(mitigated, floor);
        }

        public static float ApplyHeal(float currentHealth, float maxHealth, float healPower)
            => Math.Min(maxHealth, currentHealth + healPower);
    }
}
