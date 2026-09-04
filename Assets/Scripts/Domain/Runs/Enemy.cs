using Game.Domain.Characters;
using Game.Domain.Common;

namespace Game.Domain.Runs
{
    public class Enemy
    {
        public ContentId Id { get; }
        public CharacterStats Stats { get; }

        public Enemy(ContentId id, CharacterStats stats)
        {
            Id = id;
            Stats = stats;
        }

        public bool IsAlive => Stats.IsAlive;
    }
}
