using System.Collections.Generic;
using Game.Domain.Common;
using Game.Domain.Talents;

namespace Game.Domain.Characters
{
    /// <summary>
    /// One roster character (player-owned). NpcCompanion wraps this rather than duplicating it,
    /// so combat code always deals with "a Character with an efficiency multiplier applied",
    /// never two parallel entity types.
    /// </summary>
    public sealed class Character
    {
        public ContentId InstanceId { get; }
        public CharacterClass Class { get; }
        public CharacterStats Stats { get; }
        public IReadOnlyList<Ability> Abilities { get; }
        public TalentTree Talents { get; }

        public bool IsAlive => Stats.IsAlive;

        public Character(
            ContentId instanceId,
            CharacterClass characterClass,
            CharacterStats stats,
            IReadOnlyList<Ability> abilities,
            TalentTree talents)
        {
            InstanceId = instanceId;
            Class = characterClass;
            Stats = stats;
            Abilities = abilities;
            Talents = talents;
        }
    }
}
