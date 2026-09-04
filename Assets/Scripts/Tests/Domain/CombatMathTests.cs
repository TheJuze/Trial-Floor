using NUnit.Framework;
using Game.Domain.Combat;

namespace Game.Domain.Tests
{
    public class CombatMathTests
    {
        [Test]
        public void CalculateDamage_SubtractsDefenseFromRawDamage()
        {
            var damage = CombatMath.CalculateDamage(attackPower: 100f, defense: 30f);
            Assert.AreEqual(70f, damage, 0.001f);
        }

        [Test]
        public void CalculateDamage_NeverGoesBelowMinimumFraction()
        {
            var damage = CombatMath.CalculateDamage(attackPower: 100f, defense: 1000f);
            Assert.AreEqual(5f, damage, 0.001f); // 5% chip-damage floor of the raw 100
        }

        [Test]
        public void ApplyHeal_ClampsToMaxHealth()
        {
            var healed = CombatMath.ApplyHeal(currentHealth: 90f, maxHealth: 100f, healPower: 50f);
            Assert.AreEqual(100f, healed, 0.001f);
        }
    }
}
