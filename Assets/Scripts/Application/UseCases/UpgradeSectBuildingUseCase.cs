using Game.Domain.Common;
using Game.Domain.Sect;

namespace Game.Application.UseCases
{
    /// <summary>Any contributing member can call this - it never checks "am I the leader".
    /// Cost follows Sect building's NextCost = BaseCost * GrowthRate ^ Level.</summary>
    public sealed class UpgradeSectBuildingUseCase
    {
        public bool Execute(Sect sect, SectContribution contribution, ContentId buildingId, float baseCost, float growthRate)
        {
            var building = sect.GetOrCreateBuilding(buildingId, baseCost, growthRate);
            var cost = building.NextCost;

            if (!contribution.TrySpend(cost)) return false;

            building.Upgrade();
            return true;
        }
    }
}
