using System;
using Game.Domain.Party;
using Game.Domain.Runs;

namespace Game.Domain.Progression
{
    /// <summary>Pure formulas for run progression: death loss/conversion, NPC efficiency
    /// scaling. Values match docs/ARCHITECTURE.md's MVP numbers (30% loss, 60-80% NPC).</summary>
    public static class ProgressionMath
    {
        public const float DefaultDeathLossRate = 0.30f;

        public static DeathResult ResolveDeath(int floorReached, float runResource, float lossRate = DefaultDeathLossRate)
        {
            var lost = runResource * lossRate;
            var converted = runResource - lost;
            return new DeathResult(floorReached, lost, converted);
        }

        public static float NpcEfficiencyAtUpgradeLevel(int upgradeLevel, float perLevel = 0.01f)
        {
            var value = NpcCompanion.BaseEfficiency + upgradeLevel * perLevel;
            return Math.Min(NpcCompanion.MaxEfficiency, value);
        }
    }
}
