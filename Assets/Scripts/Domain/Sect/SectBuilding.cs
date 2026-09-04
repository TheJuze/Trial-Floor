using System;
using Game.Domain.Common;

namespace Game.Domain.Sect
{
    /// <summary>Sect building. Upgradeable by any contributing member, not just a leader -
    /// see Sect.cs and SectVotingSystem in Application.</summary>
    public sealed class SectBuilding
    {
        public ContentId Id { get; }
        public int Level { get; private set; }
        public float BaseCost { get; }
        public float GrowthRate { get; }

        public SectBuilding(ContentId id, float baseCost, float growthRate = 1.27f, int level = 0)
        {
            Id = id;
            BaseCost = baseCost;
            GrowthRate = growthRate;
            Level = level;
        }

        /// <summary>NextCost = BaseCost * GrowthRate ^ Level, per the design doc.</summary>
        public float NextCost => BaseCost * (float)Math.Pow(GrowthRate, Level);

        public void Upgrade() => Level++;
    }
}
