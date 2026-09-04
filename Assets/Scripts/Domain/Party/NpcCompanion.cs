using System;
using Game.Domain.Characters;

namespace Game.Domain.Party
{
    /// <summary>
    /// Wraps a Character with an efficiency multiplier so combat code treats NPCs and real
    /// players identically (same Character, same Ability list) - only the output is scaled.
    /// Base 60%, upgradeable up to 80% (see design doc). Never allowed to reach 100%: coop
    /// with real players must stay strictly better than filling with NPCs.
    /// </summary>
    public sealed class NpcCompanion
    {
        public const float BaseEfficiency = 0.60f;
        public const float MaxEfficiency = 0.80f;

        public Character Character { get; }
        public float EfficiencyMultiplier { get; private set; }

        public NpcCompanion(Character character, float efficiencyMultiplier = BaseEfficiency)
        {
            Character = character;
            EfficiencyMultiplier = Clamp(efficiencyMultiplier);
        }

        public void UpgradeEfficiency(float delta)
        {
            EfficiencyMultiplier = Clamp(EfficiencyMultiplier + delta);
        }

        private static float Clamp(float value) => Math.Min(MaxEfficiency, Math.Max(BaseEfficiency, value));
    }
}
