using Game.Domain.Common;

namespace Game.Domain.Talents
{
    /// <summary>Static talent definition. Some talents automate an ability (see AutomationRule
    /// in Domain.Automation) instead of granting a stat bonus.</summary>
    public sealed class Talent
    {
        public ContentId Id { get; }
        public int MaxRank { get; }
        public bool UnlocksAutomation { get; }

        public Talent(ContentId id, int maxRank, bool unlocksAutomation = false)
        {
            Id = id;
            MaxRank = maxRank;
            UnlocksAutomation = unlocksAutomation;
        }
    }
}
