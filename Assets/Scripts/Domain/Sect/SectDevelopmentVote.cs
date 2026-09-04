using Game.Domain.Common;

namespace Game.Domain.Sect
{
    /// <summary>Non-binding: whoever spends the resource picks the upgrade. Votes are shown
    /// to that player as a recommendation, per the design doc.</summary>
    public sealed class SectDevelopmentVote
    {
        public string PlayerId { get; }
        public ContentId RecommendedBuildingId { get; }

        public SectDevelopmentVote(string playerId, ContentId recommendedBuildingId)
        {
            PlayerId = playerId;
            RecommendedBuildingId = recommendedBuildingId;
        }
    }
}
