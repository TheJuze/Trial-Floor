using UnityEngine;
using Game.Domain.Characters;

namespace Game.Content.Classes
{
    /// <summary>
    /// Designer-facing data for one character class (e.g. "class_sword_cultivator"). Converted
    /// into Domain.Characters.Character by Infrastructure.Config.UnityConfigRepository - Domain
    /// never references this type.
    /// </summary>
    [CreateAssetMenu(menuName = "Game/Content/Character Class", fileName = "NewCharacterClass")]
    public sealed class CharacterClassDefinition : ScriptableObject
    {
        [Tooltip("Stable id, e.g. class_sword_cultivator. Never rename after content ships.")]
        [SerializeField] private string stableId;
        [SerializeField] private CombatRole role;

        [Header("Base stats")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float attackPower = 10f;
        [SerializeField] private float defense = 5f;
        [SerializeField] private float healPower = 0f;

        [Header("Abilities")]
        [SerializeField] private AbilityDefinition[] abilities;

        public string StableId => stableId;
        public CombatRole Role => role;
        public float MaxHealth => maxHealth;
        public float AttackPower => attackPower;
        public float Defense => defense;
        public float HealPower => healPower;
        public AbilityDefinition[] Abilities => abilities;
    }
}
