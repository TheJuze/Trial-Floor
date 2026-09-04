using System.Collections.Generic;
using Game.Domain.Common;

namespace Game.Domain.Sect
{
    /// <summary>Shared co-op progression aggregate. In the MVP this can be a single local
    /// "sect of 1-4" instance; nothing here assumes a networked backend, so it can later be
    /// rehosted behind a real multiplayer session (see IPartySessionService).</summary>
    public sealed class Sect
    {
        public const float InitialContributionRate = 0.20f;
        public const float LegacyBonusRate = 0.15f;

        private readonly Dictionary<string, SectBuilding> _buildings = new Dictionary<string, SectBuilding>();
        private readonly Dictionary<string, SectContribution> _contributions = new Dictionary<string, SectContribution>();
        private readonly List<SectDevelopmentVote> _votes = new List<SectDevelopmentVote>();

        public IReadOnlyCollection<SectBuilding> Buildings => _buildings.Values;
        public IReadOnlyList<SectDevelopmentVote> Votes => _votes;

        public SectBuilding GetOrCreateBuilding(ContentId id, float baseCost, float growthRate = 1.27f)
        {
            if (!_buildings.TryGetValue(id.Value, out var building))
            {
                building = new SectBuilding(id, baseCost, growthRate);
                _buildings[id.Value] = building;
            }
            return building;
        }

        public SectContribution GetOrCreateContribution(string playerId)
        {
            if (!_contributions.TryGetValue(playerId, out var contribution))
            {
                contribution = new SectContribution(playerId);
                _contributions[playerId] = contribution;
            }
            return contribution;
        }

        public void CastVote(string playerId, ContentId recommendedBuildingId)
        {
            _votes.RemoveAll(v => v.PlayerId == playerId);
            _votes.Add(new SectDevelopmentVote(playerId, recommendedBuildingId));
        }

        /// <summary>solo -> co-op: new (not yet converted) PersonalBaseValue becomes 20% initial
        /// Sect contribution.</summary>
        public static float ConvertPersonalBaseToInitialContribution(float newPersonalBaseValue)
            => newPersonalBaseValue * InitialContributionRate;

        /// <summary>Leaving a sect: contributed resources aren't refunded, but the player keeps
        /// ~15% of their lifetime contribution as a Legacy Bonus.</summary>
        public static float CalculateLegacyBonus(float lifetimeContribution)
            => lifetimeContribution * LegacyBonusRate;
    }
}
