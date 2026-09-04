using UnityEngine;

namespace Game.Content.SectBuildings
{
    [CreateAssetMenu(menuName = "Game/Content/Sect Building", fileName = "NewSectBuilding")]
    public sealed class SectBuildingDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private float baseCost = 100f;
        [Tooltip("NextCost = BaseCost * GrowthRate ^ Level. Design doc default: 1.25-1.30.")]
        [SerializeField] private float growthRate = 1.27f;

        public string StableId => stableId;
        public float BaseCost => baseCost;
        public float GrowthRate => growthRate;
    }
}
