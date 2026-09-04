using Game.Domain.Characters;
using Game.Domain.Common;
using Game.Domain.Profile;

namespace Game.Application.UseCases
{
    public sealed class UpgradeTalentUseCase
    {
        public bool Execute(Character character, PlayerProfile profile, ContentId talentId, int maxRank, float cost)
        {
            if (!profile.TrySpendPermanentCurrency(cost)) return false;

            var node = character.Talents.GetOrCreate(talentId, maxRank);
            return node.TryUpgrade();
        }
    }
}
