using System.Collections.Generic;
using Game.Domain.Characters;
using Game.Domain.Common;
using Game.Domain.Party;
using Game.Domain.Trials;

namespace Game.Application.Ports
{
    /// <summary>
    /// Port for turning content ids into Domain objects. Application/Domain never see
    /// ScriptableObjects - Infrastructure.Config implements this against Game.Content assets
    /// and does the conversion. Swappable later for a networked catalog without touching a
    /// single use case.
    /// </summary>
    public interface IConfigRepository
    {
        Character CreateCharacter(ContentId classId, ContentId instanceId);
        NpcCompanion CreateNpcCompanion(ContentId classId, ContentId instanceId);
        TrialScroll GetTrialScroll(ContentId scrollId);
        IReadOnlyList<ContentId> GetTrialScrollChoicesForFloor(int floorNumber);
        SectBuildingTemplate GetSectBuildingTemplate(ContentId buildingId);
    }

    public readonly struct SectBuildingTemplate
    {
        public ContentId Id { get; }
        public float BaseCost { get; }
        public float GrowthRate { get; }

        public SectBuildingTemplate(ContentId id, float baseCost, float growthRate)
        {
            Id = id;
            BaseCost = baseCost;
            GrowthRate = growthRate;
        }
    }
}
