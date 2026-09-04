using Game.Domain.Common;

namespace Game.Domain.Talents
{
    /// <summary>A character's progress in one Talent.</summary>
    public sealed class TalentNode
    {
        public ContentId TalentId { get; }
        public int Rank { get; private set; }
        public int MaxRank { get; }

        public bool IsUnlocked => Rank > 0;

        public TalentNode(ContentId talentId, int maxRank)
        {
            TalentId = talentId;
            MaxRank = maxRank;
        }

        public bool TryUpgrade()
        {
            if (Rank >= MaxRank) return false;
            Rank++;
            return true;
        }
    }
}
