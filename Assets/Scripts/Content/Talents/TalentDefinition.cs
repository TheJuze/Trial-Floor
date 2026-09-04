using UnityEngine;

namespace Game.Content.Talents
{
    [CreateAssetMenu(menuName = "Game/Content/Talent", fileName = "NewTalent")]
    public sealed class TalentDefinition : ScriptableObject
    {
        [SerializeField] private string stableId;
        [SerializeField] private int maxRank = 1;
        [SerializeField] private bool unlocksAutomation;
        [SerializeField] private float costPerRank = 100f;

        public string StableId => stableId;
        public int MaxRank => maxRank;
        public bool UnlocksAutomation => unlocksAutomation;
        public float CostPerRank => costPerRank;
    }
}
